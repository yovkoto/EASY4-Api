namespace Light.Easy.Domain.Security
{
    using System;
    using System.Collections.Generic;
    using System.Net;
    using System.Reflection;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Shared.Error;
    using MassTransit;
    using Microsoft.AspNetCore.Http;
    using MongoDB.Bson.Serialization.Attributes;
    using Newtonsoft.Json;
    using System.Linq;
    using System.Data;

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

    public interface IOperationContextTyped : IOperationContext
    {
        OperationContext Unwrap();

        object Extract();

        object Extract(HttpContext http);
    }

    public class BaseWrapperResponse : ContainsErrorBase
    {
        public HttpStatusCode Status { get; set; }

        public static BaseWrapperResponse NoContent()
        {
            return new BaseWrapperResponse
            {
                Status = HttpStatusCode.NoContent
            };
        }

        public static BaseWrapperResponse Accepted()
        {
            return new BaseWrapperResponse
            {
                Status = HttpStatusCode.Accepted
            };
        }

        public static BaseWrapperResponse Ok(object data)
        {
            return new BaseWrapperResponse
            {
                Status = HttpStatusCode.OK,
                Data = data
            };
        }

        public void Run<T>(OperationContextTyped<T> context, Func<OperationContextTyped<T>, object> func)
            where T : class, new()
        {
            this.Data = func.Invoke(context);
        }

        public static async Task<BaseWrapperResponse> CreateAsync<T>(
            OperationContextTyped<T> context,
            Func<OperationContextTyped<T>, Task<object>> func,
            HttpStatusCode status = HttpStatusCode.OK)
            where T : class, new()
            => new BaseWrapperResponse()
            {
                Data = await func.Invoke(context),
                Status = status
            };

        public static BaseWrapperResponse Create<T>(OperationContextTyped<T> context, Func<OperationContextTyped<T>, object> func)
            where T : class, new()
            => new BaseWrapperResponse()
            {
                Data = func.Invoke(context)
            };

        public async Task RunAsync<T>(OperationContextTyped<T> context, Func<OperationContextTyped<T>, Task<object>> func)
            where T : class, new()
        {
            this.Data = await func.Invoke(context);
        }

        public void Apply<T>(OperationContextTyped<T> context, Action<OperationContextTyped<T>> apply)
            where T : class, new()
        {
            apply.Invoke(context);
        }
    }

    public class OperationContextTyped<T> : OperationContext, IOperationContextTyped
        where T : class, new()
    {
        public T GetModel() => this.Extract() as T;

        public T GetModel(HttpContext http) => this.Extract(http) as T;

        public OperationContext Unwrap()
        {
            var o = this as OperationContext;

            if (o.Id == Guid.Empty)
            {
                o.Id = Guid.NewGuid();
            }

            this.Extract();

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

        /// <summary>
        /// Will try to cast the delivered JObject (from api-call) to the typed param T.
        /// </summary>
        /// <returns> Model as T.</returns>
        public object Extract() => this.Extract(null);

        public object Extract(HttpContext http)
        {
            if (this.Model != null && this.Model.GetType() == typeof(Newtonsoft.Json.Linq.JObject))
            {
                var m = JsonConvert.DeserializeObject<T>(this.Model.ToString());

                if (m != null)
                {
                    this.Model = m;
                }
            }

            // 2023-11-11 sm assign the operationId to the model.
            if (this.Model is IOperationOffspring)
            {
                (this.Model as IOperationOffspring).OperationId = this.Id;
            }

            // 2023-10-03 sm auto extract creator if needed
            if (http != null && this.Model is IHasCreator)
            {
                if (string.IsNullOrEmpty((this.Model as IHasCreator).Creator))
                {
                    var p = EasyPrincipal.FromContext(http);

                    (this.Model as IHasCreator).Creator = p.Username;
                }
            }

            return this.Model;
        }
    }

    [BsonDiscriminator("OperationContext")]
    public class OperationContext : IOperationContext, IHasCreator, IHasId
    {
        public Guid? KId { get; set; }

        public Guid Id { get; set; }

        public Guid? ParentId { get; set; }

        public virtual object Model { get; set; }

        public ERequestType Type { get; set; }

        public OperationData Data { get; set; }

        public EasyPrincipal Principal { get; set; }

        public OperationReaction Reaction { get; set; }

        public ClientContext ClientContext { get; set; }

        // todo: (sm 2023-10-14) extract creator from context
        public string Creator
        {
            get
            {
                var p = this.GetPrincipal();
                return p == null ? null : p.Username;
            }

            set
            {
            }
        }

        /// <summary>
        /// 2023-10-14 sm.
        /// </summary>
        public OperationContext Child { get; set; }

        /// <summary>
        /// represents the version of the easy.
        /// </summary>
        public string Compatibility { get; private set; }

        public string Token { get; set; } = string.Empty;

        public OperationContext Clone(object newModel) => new OperationContext()
        {
            KId = this.KId,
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

        public void SetPrincipal(HttpContext httpContext)
        {
            this.Principal = EasyPrincipal.FromContext(httpContext);
        }

        /// <summary>
        /// Will find the initial principal and return its model since this is the one sent by user.
        /// </summary>
        /// <param name="source">A object to start from <see cref="OperationContext"/></param>
        /// <returns>The inital operation model.</returns>
        public EasyPrincipal GetPrincipal(OperationContext source = null)
        {
            var c = source ?? this;

            if (c.Child != null)
            {
                return this.GetPrincipal(c.Child);
            }

            return c.Principal;
        }

        /// <summary>
        /// Will find the initial operation and return its model since this is the one requested by user.
        /// </summary>
        /// <param name="source">A object to start from <see cref="OperationContext"/></param>
        /// <returns>The inital operation model.</returns>
        public object GetInitialModel(OperationContext source = null)
        {
            var c = source ?? this;

            if (c.Child != null)
            {
                return this.GetInitialModel(c.Child);
            }

            return c.Model;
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

        public async Task<NetResult> ReactAsync(IBus bus, object data)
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
            else if (this.Reaction.Type == EOperationResponse.Hub)
            {
                // in the reaction there is property Hub
                // there is a property string Hub that we use to locate the Hub we want to use via reflection
                // without using dependency injections
                string hubName = Reaction.Hub.HubName;
                Assembly targetAssembly = Assembly.Load("Light.Easy.Gateway.Api");

                if (targetAssembly == null)
                    return null;

                Type[] types = targetAssembly.GetTypes();
                string desiredNamespace = "Light.Easy.Gateway.Api.Hubs";

                foreach (Type type in types)
                {
                    if (type.Namespace != desiredNamespace)
                        continue;

                    if (type.Name != hubName)
                        continue;

                    object hubInstance = Activator.CreateInstance(type);

                    Type hubType = hubInstance.GetType();
                    MethodInfo hubMethod = hubType.GetMethod(Reaction.Hub.MethodName, new[] { typeof(string), typeof(string), typeof(string) });
                    hubMethod.Invoke(hubInstance, new[] { Principal.Identity.Name, "9395eee1-94e3-c5ed-34ff-0d5da47073f7", data });
                }
            }
            else
            {
                ISendEndpoint ep = await bus.GetSendEndpoint(new Uri(this.Reaction.Url.ToLower()));
                var t = System.Type.GetType(this.Reaction.TypeConsumer);
                await ep.Send(data.CastJson(t), t);
            }

            return null;
        }

        public object GetId() => this.Id;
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

        public string TypeConsumer { get; set; }

        public OperationHub Hub { get; set; }

        public OperationBus Bus { get; set; }
    }

    public class OperationHub
    {
        public string HubName { get; set; }

        public string MethodName { get; set; }

        public UserInfo UserInfo { get; set; }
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
