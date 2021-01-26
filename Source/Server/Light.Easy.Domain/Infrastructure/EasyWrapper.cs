using Light.Easy.Domain.Shared;
using Light.Easy.Domain.Shared.Error;
using Light.Easy.Domain.Web.Controllers;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Light.Easy.Domain.Infrastructure
{
    public enum EStatus
    { 
        undefined = 0,
        ok = 1,
        failed = 2
    }

    public class EasyWrapper<T>
    {
        public T data { get; set; }

        public EStatus status { get; private set; }

        public EasyException exception { get; set; }

        public static async Task<EasyWrapper<S>> RunAsync<S, V>(Func<S> runnable,
            V model)
        {
            var rapi = new EasyWrapper<S>();

            await Task.Run(() =>
            {
                rapi = EasyWrapper<S>.RunInner<V>(runnable, model);
            });

            return rapi; 
        }

        public static EasyWrapper<T> RunInner<V>(Func<T> runnable, V model)
        {
            var wrap = new EasyWrapper<T>()
            {
                status = EStatus.failed
            };

            try
            {
                wrap.data = runnable.Invoke();

                wrap.status = EStatus.ok;
            }
            catch (EasyException aex)
            {
                wrap.exception = aex;
            }
            catch (Exception ex)
            {
                wrap.exception = new EasyException(ex);
            }

            return wrap;
        }

        //public static async Task<EasyWrapper<S>> RunAutoAsync<S, V>(Func<S> runnable, V model)
        //{
        //    var rapi = new EasyWrapper<S>();

        //    await Task.Run(() =>
        //    {
        //        rapi = EasyWrapper<S>.RunInner<V>(runnable, model);
        //    });

        //    return rapi; 
        //}

        ContentResult GetResult() {
            ContentResult cr = new ContentResult();
            cr.Content = JsonConvert.SerializeObject(this);
            cr.ContentType = Constants.HttpContentType.ApplicationJson;
            cr.StatusCode = (int) (this.status == EStatus.ok ? HttpStatusCode.OK : HttpStatusCode.InternalServerError);

            return cr;
        }

        public static async Task<ContentResult> RunAutoAsync<S, V>(
            Func<S> runnable,
            V model,
            Action<EasyWrapper<S>> completer)
        {
            var rapi = new EasyWrapper<S>();

            await Task.Run(() =>
            {
                rapi = EasyWrapper<S>.RunInner<V>(runnable, model);

                completer?.Invoke(rapi);
            });

            return rapi.GetResult();
        }
    }
}
