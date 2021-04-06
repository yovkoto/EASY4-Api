namespace Light.Easy.Domain.Security
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Shared.Error;
    using Microsoft.AspNetCore.Http;
    using System;
    using System.Text.Json.Serialization;

    public enum EOperationResponse
    {
        /// <summary>
        /// result is being pushed to bus
        /// </summary>
        Bus = 1,
        /// <summary>
        /// A callback url has to be deliverd so the service cann push the response to it
        /// </summary>
        Callback = 2,
        /// <summary>
        /// Direct delivery, should be the default 
        /// </summary>
        Return = 4
    }

    public class OperationContextTyped<T> : OperationContext
        where T : class, new()
    {
        public new virtual T model { get; set; }

        public OperationContext Unwrap()
        {
            var o = this as OperationContext;
            o.model = this.model as T;
            return o;
        }
    }

    public class OperationContext
    {
        public Guid id { get; set; }

        public Guid? parentId { get; set; }

        public virtual object model { get; set; }

        public ERequestType type { get; set; }

        public OperationData data { get; set; }

        public EasyPrincipal principal { get; set; }

        public OperationReaction reaction { get; set; }

        public ClientContext clientContext { get; set; }

        /// <summary>
        /// represents the version of the easy
        /// </summary>
        public string compatibility { get; private set; }

        public OperationContext Clone(object newModel) => new OperationContext()
        {
            id = this.id,
            parentId = this.parentId,
            principal = this.principal,
            compatibility = this.compatibility,
            reaction = this.reaction,
            data = this.data,
            model = newModel
        };

        public static OperationContext CreateInstanceFromHttp(HttpContext httpContext, Action<OperationContext> apply = null)
        {
            OperationContext ctx = new OperationContext();

            //ctx.principal = EasyPrincipal.FromContext(httpContext);

#if DEBUG
            ctx.principal = EasyPrincipal.ForDemo();
#endif

            if (httpContext.Request.Headers.ContainsKey(Constants.Security.EasyContext))
            {
                ctx.compatibility = httpContext.Request.Headers[Constants.Security.EasyContext];
            }

            apply?.Invoke(ctx);

            return ctx;
        }
    }

    public class ClientContext
    { 
        public string clientId { get; set; }
    }

    public class OperationData
    {
        public string clientIp { get; set; }

        public string userAgent { get; set; }
    }

    public class OperationReaction
    {
        /// <summary>
        /// How should be the response delivered
        /// </summary>
        public EOperationResponse type { get; set; } = EOperationResponse.Return;

        public string url { get; set; }
    }

    public class OperationResponse : IContainsError
    {
        public object data { get; set; }

        public object context { get; set; }

        public EasyException error { get; set; }

        public ApiError apiError { get; set; }

        public string compatibility { get; set; }

        /// <summary>
        /// Will add an Error object to current object, if supported
        /// </summary>
        /// <param name="error">The <see cref="EasyException"/> to be added </param>
        /// <exception cref="System.ArgumentException">Thrown whrn object does not implement IContainsError</exception>
        public void AppendError(EasyException error)
        {
            if (this is IContainsError)
            {
                this.error = error;
            }
            else
            {
                throw new ArgumentException("Object should implement " + typeof(IContainsError).ToString());
            }
        }
    }
}
