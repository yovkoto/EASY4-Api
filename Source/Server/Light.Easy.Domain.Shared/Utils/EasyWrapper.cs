namespace Light.Easy.Domain.Shared.Utils
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Shared.Error;
    using Microsoft.AspNetCore.Mvc;
    using Newtonsoft.Json;
    using System;
    using System.Net;
    using System.Threading.Tasks;

    public enum EStatus
    {
        undefined = 0,
        ok = 1,
        failed = 2
    }

    public class EasyWrapper<T>
    {
        public T Data { get; set; }

        public EStatus Status { get; private set; }

        public EasyException Exception { get; set; }

        public static async Task<EasyWrapper<TResult>> RunAsync<TResult>(Func<TResult> runnable)
        {
            var rapi = new EasyWrapper<TResult>();

            await Task.Run(() =>
            {
                rapi = EasyWrapper<TResult>.RunInner<object>(runnable, null);
            });

            return rapi;
        }

        public static async Task<EasyWrapper<TResult>> RunAsync<TResult, TTModel>(Func<TResult> runnable,
            TTModel model)
        {
            var rapi = new EasyWrapper<TResult>();

            await Task.Run(() =>
            {
                rapi = EasyWrapper<TResult>.RunInner(runnable, model);
            });

            return rapi;
        }

        public static EasyWrapper<T> RunInner<V>(Func<T> runnable, V model)
        {
            var wrap = new EasyWrapper<T>
            {
                Status = EStatus.failed
            };

            try
            {
                wrap.Data = runnable.Invoke();

                wrap.Status = EStatus.ok;
            }
            catch (EasyException aex)
            {
                wrap.Exception = aex;
            }
            catch (Exception ex)
            {
                wrap.Exception = new EasyException(ex);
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

        ContentResult GetResult()
         => new ContentResult
         {
             Content = JsonConvert.SerializeObject(this),
             ContentType = Constants.HttpContentType.ApplicationJson,
             StatusCode = (int)(this.Status == EStatus.ok ? HttpStatusCode.OK : HttpStatusCode.InternalServerError)
         };

        public static async Task<ContentResult> RunAutoAsync<S, V>(
            Func<S> runnable,
            V model,
            Action<EasyWrapper<S>> completer)
        {
            var rapi = new EasyWrapper<S>();

            await Task.Run(() =>
            {
                rapi = EasyWrapper<S>.RunInner(runnable, model);

                completer?.Invoke(rapi);
            });

            return rapi.GetResult();
        }
    }
}
