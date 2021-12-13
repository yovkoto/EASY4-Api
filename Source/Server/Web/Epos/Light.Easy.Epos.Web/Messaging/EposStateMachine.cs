namespace Light.Easy.Epos.Web.Messaging
{
    using Automatonymous;
    using Light.Easy.Epos.Domain.Configuration;
    using Light.Easy.Epos.Domain.Messaging;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using System;
    using System.IO;
    using System.Xml.Linq;
    using Domain.Xml.Extensions;
    using Light.Easy.Epos.Domain;
    using System.Text;
    using System.Threading.Tasks;
    using System.Net.Http;
    using Light.Easy.Domain.Abstractions;

    public class EposState : SagaStateMachineInstance, MassTransit.Saga.ISagaVersion
    {
        public int Version { get; set; }

        public string CurrentState { get; set; }

        public Guid CorrelationId { get; set; }

        public Guid? ExpirationTokenId { get; set; }

        public Guid? CheckResponseTokenId { get; set; }

        public string ResponseAddress { get; internal set; }

        public EposRequestSettings Settings { get; set; }

        public string OrderId { get; set; }

        public Stream XmlRequest { get; set; }

        public Stream XmlResponse { get; internal set; }

        public bool IsPdf { get; internal set; }

        public bool HasError { get; internal set; }
    }

    public class EposStateMachine : MassTransitStateMachine<EposState>
    {
        public const string OrderToCorrelationMapHashKey = "epos-hash-order-corelation";
        public const string EposCheckResponseCacheLockKey = "eposCheckResponseRunning";

        public EposStateMachine(ILogger<EposStateMachine> logger, IOptionsMonitor<EposSettings> settings, ICache cache)
        {
            InstanceState(x => x.CurrentState);

            Event(() => this.EposStartRequest, x =>
            {
                x.CorrelateById(x => x.CorrelationId, m => m.Message.CorrelationId);

                x.SetSagaFactory(context =>
                {
                    string xmlRaw = context.Message.Xml.Value.GetAwaiter().GetResult();
                    return new EposState
                    {
                        CorrelationId = context.Message.CorrelationId,
                        ResponseAddress = context.ResponseAddress?.ToString(),
                        Settings = context.Message.Settings,
                        OrderId = XDocument.Parse(xmlRaw).GetOrderIdFromDocument("requests"),
                        XmlRequest = new MemoryStream(Encoding.UTF8.GetBytes(xmlRaw))
                    };
                });
            });

            Event(() => this.EposResponse, x => x.CorrelateById(context => context.Message.CorrelationId));

            Schedule(() => this.ProcessExpired, x => x.ExpirationTokenId, x =>
            {
                x.Delay = TimeSpan.FromSeconds(settings.CurrentValue.EposTimeoutRequestSecs);
            });

            Schedule(() => this.CheckResponseSchedule, instance => instance.CheckResponseTokenId, s =>
            {
                s.Delay = TimeSpan.FromSeconds(settings.CurrentValue.EposDelayCheckResponseSecs);
                s.Received = r => r.CorrelateById(context => context.Message.CorrelationId);
            });

            Initially(
                When(this.EposStartRequest)
                    .Then(async x =>
                    {
                        await cache.HashSetAsync(OrderToCorrelationMapHashKey, x.Instance.OrderId, x.Instance.CorrelationId);
                    })
                    .PublishAsync(x => x.Init<IEposRequestMessage>(new
                    {
                        x.Instance.CorrelationId
                    }))
                    .Schedule(this.ProcessExpired,
                        context => context.Init<IExpired>(new
                        {
                            context.Instance.CorrelationId,
                            ExpirationTokenId = context.Instance.CorrelationId
                        }))
                    .Schedule(this.CheckResponseSchedule, context => context.Init<IEposCheckResponseMessage>(new { CorrelationId = NewId.NextGuid() }))
                .TransitionTo(Submitted));

            During(Submitted,
                 When(CheckResponseSchedule.Received)
                 .IfAsync(async c => !(await cache.GetObjectAsync<bool>(EposCheckResponseCacheLockKey)), c => c
                 .ThenAsync(async x => await cache.SetObjectAsync(EposCheckResponseCacheLockKey, true))
                 .PublishAsync(context => context.Init<IEposCheckResponseMessage>(new { CorrelationId = NewId.NextGuid() }))));

            DuringAny(
              When(Expired)
                   .TransitionTo(this.Received)
                   .ThenAsync(async x => await cache.SetObjectAsync(EposCheckResponseCacheLockKey, false))
                   .ThenAsync(async x =>
                   {
                       await cache.HashDeleteAsync(OrderToCorrelationMapHashKey, x.Instance.OrderId);
                       logger.LogWarning("timeout!!!!!" + x.Data.CorrelationId);
                   })
                   .Finalize(),

              When(EposResponse)
                .TransitionTo(this.Received)
                .Then(async c =>
                {
                    Stream stream = await c.Data.Xml.Value;
                    c.Instance.IsPdf = c.Data.IsPdf;
                    c.Instance.HasError = !c.Data.IsOkey;
                    c.Instance.XmlResponse = stream;
                })
                .ThenAsync(async x => await cache.SetObjectAsync(EposCheckResponseCacheLockKey, false))
                .ThenAsync(c => Task.Run(() =>
                {
                    using var ms = new MemoryStream();
                    c.Instance.XmlResponse.CopyTo(ms);
                    logger.LogInformation(Encoding.UTF8.GetString(ms.ToArray()));
                    c.Instance.XmlResponse.Position = 0;
                }))
                .If(c => settings.CurrentValue.CopyResponseFiles, c => c.PublishAsync(context =>
                 context.Init<ISaveToFtpMessage>(new
                 {
                     context.Instance.OrderId,
                     Xml = context.Instance.XmlRequest
                 })))
                .If(c => !string.IsNullOrEmpty(c.Instance.ResponseAddress), c => c.ThenAsync(async c =>
                {
                    var responseEndpoint = await c.GetSendEndpoint(new Uri(c.Instance.ResponseAddress));
                    await responseEndpoint.Send<IEposResponseMessage>(c.Data);
                }))
                .If(c => !string.IsNullOrEmpty(c.Instance.Settings.CallbackUrl), c => c.ThenAsync(async c =>
                {
                    using HttpClient httpClient = new HttpClient();
                    if (c.Instance.IsPdf)
                    {
                        httpClient.DefaultRequestHeaders.Add(Constants.EposIsPdfHeaderName, "true");
                    }

                    if (c.Instance.HasError)
                    {
                        httpClient.DefaultRequestHeaders.Add(Constants.EposHasErrorHeaderName, "true");
                    }
                    else
                    {
                        httpClient.DefaultRequestHeaders.Add(Constants.EposHasErrorHeaderName, "false");
                    }

                    await httpClient.PostAsync(c.Instance.Settings.CallbackUrl, new StreamContent(c.Instance.XmlResponse));
                }))
                //.If(c => c.Instance.Settings.Callback != null, c => c.Then(c =>
                //{
                //    c.Instance.Settings.Callback(new EposResponse<Stream>()
                //    {
                //        Xml = c.Instance.XmlResponse
                //    });
                //}))
                .Finalize());

            SetCompletedWhenFinalized();
        }

        public State Submitted { get; private set; }
        public State Received { get; private set; }

        public Event<IEposStartRequestMessage<string>> EposStartRequest { get; private set; }
        public Event<IEposResponseMessage> EposResponse { get; private set; }
        public Event<IExpired> Expired { get; private set; }

        public Schedule<EposState, IExpired> ProcessExpired { get; private set; }
        public Schedule<EposState, IEposCheckResponseMessage> CheckResponseSchedule { get; private set; }

    }
}