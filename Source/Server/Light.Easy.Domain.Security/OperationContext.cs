namespace Light.Easy.Domain.Security
{
    using Common;
    using Common.Enums;
    using Common.Extensions;
    using Common.Interfaces;
    using Common.Models;
    using Common.Utils;
    using Light.Easy.Domain.Common.Context;
    using MassTransit;
    using Microsoft.AspNetCore.Http;
    using MongoDB.Bson.Serialization.Attributes;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using Shared.Error;
    using System;
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;
    using System.Reflection;
    using System.Threading.Tasks;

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

        public static BaseWrapperResponse NotFound(object data)
        {
            return new BaseWrapperResponse
            {
                Status = HttpStatusCode.NotFound,
                Data = data
            };
        }

        public static BaseWrapperResponse PreconditionFailed(object data = null)
        {
            return new BaseWrapperResponse
            {
                Status = HttpStatusCode.PreconditionFailed,
                Data = data
            };
        }

        public static BaseWrapperResponse Gone(object data = null)
        {
            return new BaseWrapperResponse
            {
                Status = HttpStatusCode.Gone,
                Data = data
            };
        }

        public static BaseWrapperResponse NotAcceptable(object data = null)
        {
            return new BaseWrapperResponse
            {
                Status = HttpStatusCode.NotAcceptable,
                Data = data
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

        public static BaseWrapperResponse BadRequest(object data)
        {
            return new BaseWrapperResponse
            {
                Status = HttpStatusCode.BadRequest,
                Data = data
            };
        }

        public void Run<T>(OperationContextTyped<T> context, Func<OperationContextTyped<T>, object> func)
            where T : class, new()
        {
            Data = func.Invoke(context);
        }

        public static async Task<BaseWrapperResponse> CreateAsync<T>(
            OperationContextTyped<T> context,
            Func<OperationContextTyped<T>, Task<object>> func,
            HttpStatusCode status = HttpStatusCode.OK)
            where T : class, new()
            => new BaseWrapperResponse
            {
                Data = await func.Invoke(context),
                Status = status
            };

        public static BaseWrapperResponse Create<T>(OperationContextTyped<T> context, Func<OperationContextTyped<T>, object> func)
            where T : class, new()
            => new BaseWrapperResponse
            {
                Data = func.Invoke(context)
            };

        public async Task RunAsync<T>(OperationContextTyped<T> context, Func<OperationContextTyped<T>, Task<object>> func)
            where T : class, new()
        {
            Data = await func.Invoke(context);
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
            var o = Unwrap();
            o.Principal = EasyPrincipal.FromContext(http);
            return o;
        }

        /// <summary>
        /// Will create a naOC with the given type as wrapped model. The new OC will havbe as parent the current one.
        /// </summary>
        /// <typeparam name="TNext">The type of the future object.</typeparam>
        /// <param name="data">The data.</param>
        /// <returns><see cref="OperationContextTyped{TNext}"/>.</returns>
        public OperationContextTyped<TNext> Cast<TNext>(TNext data)
            where TNext : class, new()
        {
            return new OperationContextTyped<TNext>()
            {
                Id = Guid.NewGuid(),
                ParentId = this.Id,
                Principal = this.Principal,
                Model = data
            };
        }

        // gp: added client password and login type if present in order to be able to authenticate user in front of magma if no cache is stored
        public OperationContext UnwrapTypedClient(HttpContext http, string msisdn)
        {
            var o = Unwrap();
            o.Principal = EasyPrincipal.FromContext(http);
            o.ClientContext = new ClientContext
            {
                ClientId = msisdn,
                ClientPass = this.ClientContext?.ClientPass,
                LoginType = this.ClientContext != null ? this.ClientContext.LoginType : ECustomerLoginType.undefined,
            };
            return o;
        }

        /// <summary>
        /// Will try to cast the delivered JObject (from api-call) to the typed param T.
        /// </summary>
        /// <returns> Model as T.</returns>
        public object Extract() => Extract(null);

        public object Extract(HttpContext http)
        {
            if (Model != null && Model.GetType() == typeof(JObject))
            {
                var m = JsonConvert.DeserializeObject<T>(Model.ToString());

                if (m != null)
                {
                    Model = m;
                }
            }

            // 2023-11-11 sm assign the operationId to the model.
            if (Model is IOperationOffspring)
            {
                (Model as IOperationOffspring).OperationId = Id;
            }

            // 2023-10-03 sm auto extract creator if needed
            if (http != null && Model is IHasCreator)
            {
                if (string.IsNullOrEmpty((Model as IHasCreator).Creator))
                {
                    var p = EasyPrincipal.FromContext(http);

                    if (p != null)
                    {
                        (Model as IHasCreator).Creator = p.Username;
                    }
                }
            }

            return Model;
        }

        /// <summary>
        /// Will create a new operation context object with the target type.
        /// </summary>
        /// <typeparam name="TTarget">The target type of the model <see cref="TTarget"/>.</typeparam>
        /// <returns>New operationcontext with the same id.</returns>
        public OperationContextTyped<TTarget> Cast<TTarget>()
            where TTarget : class, new()
        {
            var oc = JsonConvert.DeserializeObject<OperationContextTyped<TTarget>>(JsonConvert.SerializeObject(this));

            oc.Model = JsonConvert.DeserializeObject<TTarget>(JsonConvert.SerializeObject(this.Model));

            return oc;
        }
    }

    [BsonDiscriminator("OperationContext")]
    public class OperationContext : IOperationContext, IHasCreator, IHasId
    {
        /// <summary>
        /// A static bridge to the. It will be set in BaseHub.
        /// </summary>
        public static Action<OperationHub, object> HubBridge { get; set; }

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

        public static OperationContext CreateInstanceFromHttp(HttpContext httpContext, Action<OperationContext> apply = null)
        {
            OperationContext ctx = new OperationContext { Principal = EasyPrincipal.FromContext(httpContext) };

            if (httpContext.Request.Headers.ContainsKey(Constants.Security.EasyContext))
            {
                ctx.Compatibility = httpContext.Request.Headers[Constants.Security.EasyContext];
            }

            apply?.Invoke(ctx);

            return ctx;
        }

        public OperationContext Clone(object newModel) => new OperationContext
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

        public void SetPrincipal(HttpContext httpContext)
        {
            Principal = EasyPrincipal.FromContext(httpContext);
        }

        /// <summary>
        /// Will find the initial principal and return its model since this is the one sent by user.
        /// </summary>
        /// <param name="source">A object to start from <see cref="OperationContext"/>.</param>
        /// <returns>The inital operation model.</returns>
        public EasyPrincipal GetPrincipal(OperationContext source = null)
        {
            var c = source ?? this;

            // search whithin childs if princiapl is null.
            if (c.Child != null && c.Principal == null)
            {
                return GetPrincipal(c.Child);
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

            object o = null;

            if (c.Child != null)
            {
                o = this.GetInitialModel(c.Child);
            }
            else
            {
                o = c.Model;
            }

            // if model participates in some bus operation assign the id of current.
            if (o is IOperationOffspring)
            {
                (o as IOperationOffspring).OperationId = this.Id;
            }

            return o;
        }

        public OperationContext UnwrapClient(HttpContext http, string msisdn)
        {
            var o = this;
            o.Principal = EasyPrincipal.FromContext(http);
            o.ClientContext = new ClientContext
            {
                ClientId = msisdn
            };
            return o;
        }

        public async Task<NetResult> ReactAsync(IBus bus, object data)
        {
            switch (this.Reaction.Type)
            {
                case EOperationResponse.Callback:
                    {
                        var res = NetHelper.Run(new NetRequest
                        {
                            Method = HttpMethod.Post,
                            Url = this.Reaction.Url,
                            Data = JsonConvert.SerializeObject(data),
                            Headers = new Dictionary<string, string>
                            {
                                { "content-type", Constants.HttpContentType.ApplicationJson }
                            }
                        });

                        return res;
                    }

                case EOperationResponse.Hub:
                    {
                        // 2024-01-15 sm: only the gateway has hubs so the reaction should be transferred to the gateway.
                        if (ContainerContext.Current.Configuration.AppKey != Constants.Containers.Gateway)
                        {
                            var model = ContainerContextBridge.CreateInstance(this, data);

                            await bus.Publish(model);

                            // send back the model with th correlationid. Maybe needed later.
                            return new NetResult() { Request = new NetRequest() { Data = model } };
                        }
                        else
                        {
                            OperationContext.HubBridge.Invoke(this.Reaction.Hub, data);
                        }
                        //// in the reaction there is property Hub
                        //// there is a property string Hub that we use to locate the Hub we want to use via reflection
                        //// without using dependency injections
                        //string hubName = Reaction.Hub.HubName;
                        //Assembly targetAssembly = Assembly.Load("Light.Easy.Gateway.Api");

                        //if (targetAssembly == null)
                        //    return null;

                        //Type[] types = targetAssembly.GetTypes();
                        //string desiredNamespace = "Light.Easy.Gateway.Api.Hubs";
                        //UserInfo user = Reaction.Hub.UserInfo;
                        //foreach (Type type in types)
                        //{
                        //    if (type.Namespace != desiredNamespace)
                        //        continue;

                        //    if (type.Name != hubName)
                        //        continue;

                        //    object hubInstance = Activator.CreateInstance(type);

                        //    Type hubType = hubInstance.GetType();
                        //    MethodInfo hubMethod = hubType.GetMethod(Reaction.Hub.MethodName, new[] { typeof(string), typeof(string), typeof(string), typeof(string) });
                        //    hubMethod.Invoke(hubInstance, new[] { data, user.WindowId, user.ConnectionId, user.Username });
                        //}

                        break;
                    }

                default:
                    {
                        ISendEndpoint ep = await bus.GetSendEndpoint(new Uri(this.Reaction.Url.ToLower()));
                        var t = System.Type.GetType(Reaction.TypeConsumer);
                        await ep.Send(data.CastJson(t), t);
                        break;
                    }
            }

            return null;
        }

        public object GetId() => this.Id;

        public OperationContext Apply<T>(Action<T> applicator)
        {
            applicator.Invoke((T)(object)this.Model);

            return this;
        }

        //protected void LoadPrincipal(HttpContext httpContext)
        //{
        //    this.Principal = EasyPrincipal.FromContext(httpContext);
        //}
    }

    public class ContainerContextBridge
    {
        public OperationContext Operation { get; set; }

        public object Data { get; set; }

        public string Sender { get; set; }

        public Guid CorrelationId { get; set; }

        public static ContainerContextBridge CreateInstance(OperationContext ctx, object data) => new ContainerContextBridge() { CorrelationId = Guid.NewGuid(), Data = data, Operation = ctx, Sender = ContainerContext.Current.Configuration.AppKey };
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
        /// How should be the response delivered.
        /// </summary>
        public EOperationResponse Type { get; set; } = EOperationResponse.Return;

        public string Url { get; set; }

        public string TypeConsumer { get; set; }

        public OperationHub Hub { get; set; }

        public OperationBus Bus { get; set; }

        public static OperationReaction GetDummy(string url) => new OperationReaction() { Url = url, Type = EOperationResponse.Callback };
    }

    public class OperationHub
    {
        public string HubName { get; set; }

        public string MethodName { get; set; }

        public Guid WindowId { get; set; }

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
                Error = error;
            }
            else
            {
                throw new ArgumentException("Object should implement " + typeof(IContainsError));
            }
        }
    }
}
