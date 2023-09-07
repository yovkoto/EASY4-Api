namespace Light.Easy.Domain.Security
{
    using System;
    using System.Collections.Generic;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Utils;
    using Microsoft.AspNetCore.Http;
    using Newtonsoft.Json;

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
        Return = 4,

        /// <summary>
        /// Result will be dleivered directly over the Hub to UI
        /// </summary>
        Hub = 8
    }

    public interface IOperationContextTyped
    {
        OperationContext Unwrap();

        object GetObject();
    }

    public class OperationContextTyped<T> : OperationContext, IOperationContextTyped
        where T : class, new()
    {
        /// <summary>
        /// 2023-09-07 sm => !!! important should stay lowercase and virtual
        /// </summary>
        //public virtual T Model { get; set; }

        public T GetModel() => this.Model as T;

        public object GetObject() => this.Model;

        public OperationContext Unwrap()
        {
            var o = this as OperationContext;

            if (o.Id == Guid.Empty)
            {
                o.Id = Guid.NewGuid();
            }

            //o.Model = this.model;

            return o;
        }

        public OperationContext Unwrap(HttpContext http)
        {
            var o = this.Unwrap();
            o.Principal = EasyPrincipal.FromContext(http);
            return o;
        }

        // gp: added client password and login type if present in order to be able to authenticate user in front of magma if no cache is stored
        public OperationContext UnwrapTypedClient(HttpContext http, string msisdn)
        {
            var o = this.Unwrap();
            o.Principal = EasyPrincipal.FromContext(http);
            o.ClientContext = new ClientContext()
            {
                ClientId = msisdn,
                ClientPass = this.ClientContext.ClientPass,
                LoginType = this.ClientContext.LoginType,
            };
            return o;
        }
    }

    public interface IOperationContext
    {
        object Model { get; }
    }

    public class OperationContext : IOperationContext
    {
        public Guid Id { get; set; }

        public Guid? ParentId { get; set; }

        public virtual object Model { get; set; }

        public ERequestType Type { get; set; }

        public OperationData Data { get; set; }

        public EasyPrincipal Principal { get; set; }

        public PrincipalDTO PrincipalDTO { get; set; }

        public OperationReaction Reaction { get; set; }

        public ClientContext ClientContext { get; set; }

        /// <summary>
        /// represents the version of the easy
        /// </summary>
        public string Compatibility { get; private set; }

        public OperationContext Clone(object newModel) => new OperationContext()
        {
            Id = this.Id,
            ParentId = this.ParentId,
            Principal = this.Principal,
            Compatibility = this.Compatibility,
            Reaction = this.Reaction,
            Data = this.Data,
            Model = newModel
        };

        protected void LoadPrincipal(HttpContext httpContext)
        {
            this.Principal = EasyPrincipal.FromContext(httpContext);
        }

        public static OperationContext CreateInstanceFromHttp(HttpContext httpContext, Action<OperationContext> apply = null)
        {
            OperationContext ctx = new OperationContext();

            ctx.Principal = EasyPrincipal.FromContext(httpContext);

            if (httpContext.Request.Headers.ContainsKey(Constants.Security.EasyContext))
            {
                ctx.Compatibility = httpContext.Request.Headers[Constants.Security.EasyContext];
            }

            apply?.Invoke(ctx);

            return ctx;
        }

        public OperationContext UnwrapClient(HttpContext http, string msisdn)
        {
            var o = this;
            o.Principal = EasyPrincipal.FromContext(http);
            o.ClientContext = new ClientContext()
            {
                ClientId = msisdn
            };
            return o;
        }

        public NetResult React(object data)
        {
            if (this.Reaction.Type == EOperationResponse.Callback)
            {
                var res = NetHelper.Run(new NetRequest()
                {
                    Method = System.Net.Http.HttpMethod.Post,
                    Url = this.Reaction.Url,
                    Data = JsonConvert.SerializeObject(data),
                    Headers = new Dictionary<string, string>()
                    {
                      { "content-type", Constants.HttpContentType.ApplicationJson }
                    }
                });

                return res;
            }

            return null;
        }
    }

    // gp: added client password and login type if present in order to be able to authenticate user in front of magma if no cache is stored
    public class ClientContext
    {
        public string ClientId { get; set; }

        public string ClientPass { get; set; }

        public ECustomerLoginType LoginType { get; set; }
    }

    public class OperationData
    {
        public string ClientIp { get; set; }

        public string UserAgent { get; set; }

        public string Authorization { get; set; }
    }

    public class OperationReaction
    {
        /// <summary>
        /// How should be the response delivered
        /// </summary>
        public EOperationResponse Type { get; set; } = EOperationResponse.Return;

        public string Url { get; set; }

        public OperationHub Hub { get; set; }

        public OperationBus Bus { get; set; }
    }

    public class OperationHub
    {
        public string Hub { get; set; }

        public string ConnectionId { get; set; }

        public string WindowId { get; set; }
    }

    public class OperationBus
    {
        /// <summary>
        /// Type of consumer e.g. Light.Easy.Domain.Shared.Messaging.JournalBusRequest
        /// </summary>
        public string ConsumerType { get; set; }
    }

    public class OperationResponse : IContainsError
    {
        public object Data { get; set; }

        public object Context { get; set; }

        public EasyException Error { get; set; }

        public ApiError ApiError { get; set; }

        public string Compatibility { get; set; }

        /// <summary>
        /// Will add an Error object to current object, if supported
        /// </summary>
        /// <param name="error">The <see cref="EasyException"/> to be added </param>
        /// <exception cref="System.ArgumentException">Thrown whrn object does not implement IContainsError</exception>
        public void AppendError(EasyException error)
        {
            if (this is IContainsError)
            {
                this.Error = error;
            }
            else
            {
                throw new ArgumentException("Object should implement " + typeof(IContainsError).ToString());
            }
        }
    }
}
