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
        public EposStateMachine(ILogger<EposStateMachine> logger, IOptionsMonitor<EposSettings> settings)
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
            Event(() => this.EposResponse, x => x.CorrelateBy(x => x.OrderId, x => x.Message.OrderId));

            Schedule(() => this.ProcessExpired, x => x.ExpirationTokenId, x =>
            {
                x.Delay = TimeSpan.FromSeconds(Constants.EposTimeoutRequestSecs);
            });

            Schedule(() => CheckResponseSchedule, instance => instance.CheckResponseTokenId, s =>
            {
                s.Delay = TimeSpan.FromSeconds(Constants.EposDelayCheckResponseSecs);

                s.Received = r => r.CorrelateById(context => context.Message.CheckResponseTokenId);
            });

            Initially(
                When(EposStartRequest)
                    .PublishAsync(x => x.Init<IEposRequestMessage<Stream>>(new
                    {
                        x.Instance.OrderId,
                        Xml = x.Instance.XmlRequest
                    }))
                    .Schedule(this.ProcessExpired,
                        context => context.Init<IExpired>(new
                        {
                            context.Instance.CorrelationId,
                            ExpirationTokenId = context.Instance.CorrelationId
                        }))
                         .Schedule(this.CheckResponseSchedule, context => context.Init<IEposCheckResponseMessage>(new { CheckResponseTokenId = context.Instance.CorrelationId }))
                .TransitionTo(Submitted));

            During(Submitted,
                 When(CheckResponseSchedule.Received)
                 .Schedule(this.CheckResponseSchedule, context => context.Init<IEposCheckResponseMessage>(new { CheckResponseTokenId = context.Instance.CorrelationId }))
                 .Then(c =>
                 {
                     var debug = 2;
                 })
                 .PublishAsync(context => context.Init<IEposCheckResponseMessage>(new { CorrelationId = Guid.NewGuid() })));

            DuringAny(
              When(this.Expired)
                   .TransitionTo(this.Received)
                   .Then(x =>
                   {
                       logger.LogWarning("timeout!!!!!" + x.Data.CorrelationId);
                   })
                   .Finalize(),
              When(EposResponse)
                .TransitionTo(this.Received)
                .Then(c =>
                {
                    Stream stream = c.Data.Xml.Value.GetAwaiter().GetResult();
                    c.Instance.IsPdf = c.Data.IsPdf;
                    c.Instance.HasError = !c.Data.IsOkey;
                    c.Instance.XmlResponse = stream;
                })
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