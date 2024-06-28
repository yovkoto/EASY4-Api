namespace Light.Easy.Domain.Shared.Utils
{
    using System;
    using System.IO;
    using System.Net;
    using System.Security.Cryptography;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Interfaces;
    using Light.Easy.Domain.Shared.Models;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;
    using Newtonsoft.Json;
    using Sentry;
    using static Light.Easy.Domain.Common.Constants;

    public enum EStatus
    {
        undefined = 0,
        ok = 1,
        failed = 2
    }

    public class EasyWrapper<T>
        where T : new()
    {
        public T data { get; set; }

        public static async Task<TResult> RunAsync<TResult>(Func<TResult> runnable)
            where TResult : new()
        {
            var rapi = new TResult();

            await Task.Run(() =>
            {
                rapi = EasyWrapper<TResult>.RunInner<object>(runnable, null);
            });

            return rapi;
        }

        public static async Task<TResult> RunAsync<TResult, TModel>(
            Func<TResult> runnable,
            TModel model)
            where TResult : new()
            where TModel : class
        {
            var rapi = new TResult();

            await Task.Run(() =>
            {
                rapi = EasyWrapper<TResult>.RunInner(runnable, model);
            });

            return rapi;
        }

        public static T RunInner<V>(Func<T> runnable, V model)
            where V : class
        {
            EasyException e = null;

            var wrap = new EasyWrapper<T>
            {
                data = default
            };

            try
            {
                wrap.data = runnable.Invoke();
            }
            catch (EasyException aex)
            {
                ContainerContext.Current.Logger.Error(aex, aex.Message);

                e = aex;
            }
            catch (Exception ex)
            {
                ContainerContext.Current.Logger.Error(ex, ex.Message);

                if (ex.InnerException != null && ex.InnerException.GetType() == typeof(EasyException))
                {
                    e = (EasyException)ex.InnerException;
                }
                else
                {
                    e = new EasyException(ErrorCodes.Internal.UnknownError, ex);
                }
            }

            if (model != null)
            {
                wrap.data ??= new T();

                ((IContainsError)wrap.data).Context = new OperationContext()
                {
                    Id = ((OperationContext)(object)model).Id
                };
            }

            if (e != null)
            {
                if (wrap.data == null)
                {
                    wrap.data = new T();
                }

                ((IContainsError)wrap.data).AppendError(e);
            }

            return wrap.data;
        }

        public static async Task<T> RunInnerAsync<V>(Func<Task<T>> runnable, V model)
        {
            EasyException e = null;

            var wrap = new EasyWrapper<T>
            {
                data = default
            };

            try
            {
                wrap.data = await runnable.Invoke();
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException dbe)
            {
                ContainerContext.Current.Logger.Error(dbe, dbe.Message);

                e = new EasyException(dbe, ErrorCodes.Internal.DatabaseError);
            }
            catch (EasyException aex)
            {
                ContainerContext.Current.Logger.Error(aex, aex.Message);

                e = aex;
            }
            catch (RequestFaultException me)
            {
                if (me.Fault != null && me.Fault.Exceptions != null)
                {
                    if (me.Fault.Exceptions[0] != null)
                    {
                        e = EasyException.ParseFromApi(me.Fault.Exceptions[0].Message);
                    }
                }
            }
            catch (Exception ex)
            {
                ContainerContext.Current.Logger.Error(ex, ex.Message);

                if (ex.InnerException != null && ex.InnerException.GetType() == typeof(EasyException))
                {
                    e = (EasyException)ex.InnerException;
                }
                else
                {
                    e = new EasyException(ex);
                }
            }

            if (e != null)
            {
                if (wrap.data == null)
                {
                    wrap.data = new T();
                }

                if (wrap.data is IContainsError)
                {
                    ((IContainsError)wrap.data).AppendError(e);
                }
                else
                {
                    wrap.data = wrap.data.AppendProperty<T>(Properties.ErrorU, e.GetError());
                }

                if (SentrySdk.IsEnabled)
                {
                    SentrySdk.CaptureException(e);
                }
            }

            return wrap.data;
        }

        private ContentResult GetResult()
        {
            var e = this.data as IContainsError;

            return new ContentResult()
            {
                Content = JsonConvert.SerializeObject(this.data),
                ContentType = HttpContentType.ApplicationJson,
                StatusCode = (int)(e.Error == null ? HttpStatusCode.OK : HttpStatusCode.InternalServerError)
            };
        }

        private static IActionResult GetResult(object data)
        {
            var e = data as IContainsError;
            var output = data;
            bool isfile = false;
            bool isLegacy = false;

            HttpStatusCode customStatus = HttpStatusCode.OK;

            // 2023-08-07 sm => for reponses not implementing IContainsError
            if (data == null || (e != null && e.Error == null))
            {
                if (data == null)
                {
                    customStatus = HttpStatusCode.NoContent;
                }
                else
                {
                    var ec = data as IEasyCompatible;

                    if (ec != null)
                    {
                        output = ec.GetData();
                    }
                    else if (data is ILegacyData)
                    {
                        isLegacy = true;
                        output = (data as ILegacyData).Raw;
                    }

                    if (data is IContainsBinary)
                    {
                        isfile = true;
                    }
                }
            }
            else
            {
                if (data is IContainsError && e != null)
                {
                    output = e.Error.GetError();
                }
                else
                {
                    if (data.HasProperty(Properties.ErrorU))
                    {
                        e = new ContainsError()
                        {
                            Error = EasyException.FromApi((ApiError)data.GetProperty(Properties.ErrorU))
                        };
                    }

                    output = data;
                }
            }

            if (isfile)
            {
                var file = data as IContainsBinary;
                return new FileStreamResult(new MemoryStream(file.Binary), file.ContentType)
                {
                    FileDownloadName = file.Name
                };
            }
            else
            {
                if (output is IEasyList)
                {
                    output = (output as IEasyList).Data;
                }

                if (data is BaseWrapperResponse && e != null && e.Error == null)
                {
                    var r = data as BaseWrapperResponse;
                    output = r.Data;
                    customStatus = r.Status;
                }

                return new ContentResult()
                {
                    Content = output == null ? string.Empty : (isLegacy ? output.ToString() : JsonConvert.SerializeObject(output)),
                    ContentType = HttpContentType.ApplicationJson,
                    StatusCode = data == null || e == null || e.Error == null ? (int)customStatus : e.Error.GetHttpStatus()
                };
            }
        }

        public static async Task<IActionResult> RunAuto<S, V>(
            Func<S> runnable,
            V model,
            Action<S> completer,
            string compatibility = null)
            where S : new()
            where V : class
        {
            var rapi = new S();

            await Task.Run(() =>
            {
                rapi = EasyWrapper<S>.RunInner(runnable, model);

                completer?.Invoke(rapi);
            });

            return EasyWrapper<S>.GetResult(rapi);
        }

        public static async Task<IActionResult> RunAutoAsync<S, V>(
            Func<Task<S>> runnable,
            V model,
            Action<S> completer = null,
            string compatibility = null)
            where S : new()
        {
            var rapi = await EasyWrapper<S>.RunInnerAsync(runnable, model);

            completer?.Invoke(rapi);

            return EasyWrapper<S>.GetResult(rapi);
        }
    }
}
