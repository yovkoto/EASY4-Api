namespace Light.Easy.Epos.Web.Messaging.Sagas
{
    using Automatonymous;
    using Domain.Xml.Extensions;
    using Light.Easy.Epos.Domain.Configuration;
    using Light.Easy.Epos.Domain.Messaging;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using System;
    using System.IO;
    using System.Text;
    using System.Threading.Tasks;
    using System.Xml.Linq;

    public class EposState : SagaStateMachineInstance, MassTransit.Saga.ISagaVersion
    {
        public int Version { get; set; }

        public string CurrentState { get; set; }

        public Guid CorrelationId { get; set; }

        public Guid? ExpirationTokenId { get; set; }

        public Guid? EposCheckTokenId { get; set; }

        public string ResponseAddress { get; internal set; }

        public string OrderId { get; set; }

        public byte[] XmlRequestBytes { get; set; }

        public byte[] XmlResponseBytes { get; set; }

        public bool IsOkey { get; internal set; }

        public bool IsPdf { get; internal set; }
    }

    public class EposStateMachine : MassTransitStateMachine<EposState>
    {
        public const string OrderToCorrelationMapHashKey = "epos-hash-order-corelation";

        public EposStateMachine(ILogger<EposStateMachine> logger, IOptionsMonitor<EposSettings> settings)
        {
            InstanceState(x => x.CurrentState);
            Event(() => EposStartRequest, x => x.CorrelateById(context => context.Message.CorrelationId));
            //Event(() => this.EposStartRequest, x =>
            //{
            //    x.CorrelateById(x => x.CorrelationId, m => m.Message.CorrelationId);

            //    x.SetSagaFactory(context =>
            //    {
            //        var ms = new MemoryStream();

            //        context.Message.Xml.Value.GetAwaiter().GetResult().CopyTo(ms);

            //        var bytes = ms.ToArray();
            //        string xmlRaw = Encoding.UTF8.GetString(bytes);

            //        ms.Position = 0;
            //        return new EposState
            //        {
            //            CorrelationId = context.Message.CorrelationId,
            //            ResponseAddress = context.ResponseAddress?.ToString(),
            //            // Settings = context.Message.Settings,
            //            OrderId = XDocument.Parse(xmlRaw).GetOrderIdFromDocument("requests"),
            //            XmlRequestBytes = bytes
            //        };
            //    });
            //});

            Event(() => EposResponse, x => x.CorrelateById(context => context.Message.CorrelationId));

            Schedule(() => ProcessExpired, x => x.ExpirationTokenId, x =>
            {
                x.Delay = TimeSpan.FromSeconds(settings.CurrentValue.EposTimeoutRequestSecs);
            });

            Schedule(() => TimeForEposCheck, instance => instance.EposCheckTokenId, s =>
            {
                s.Delay = TimeSpan.FromSeconds(settings.CurrentValue.EposDelayCheckResponseSecs);

                s.Received = r => r.CorrelateById(context => context.Message.CorrelationId);
            });

            Initially(
                When(EposStartRequest)
                    .Then(x =>
                    {
                        using var ms = new MemoryStream();

                        (x.Data.Xml.Value.GetAwaiter().GetResult()).CopyTo(ms);

                        var bytes = ms.ToArray();
                        string xmlRaw = Encoding.UTF8.GetString(bytes);

                        x.Instance.ResponseAddress = x.Instance.ResponseAddress?.ToString();
                        x.Instance.OrderId = XDocument.Parse(xmlRaw).GetOrderIdFromDocument("requests");
                        x.Instance.XmlRequestBytes = bytes;
                    })
                    .PublishAsync(x => x.Init<IEposRequestMessage>(new
                    {
                        x.Instance.CorrelationId
                    }))
                    .Schedule(TimeForEposCheck, context => context.Init<ITimeForEposCheck>(new
                    {
                        context.Instance.CorrelationId
                    }))
                    .Schedule(ProcessExpired,
                        context => context.Init<IExpired>(new
                        {
                            context.Instance.CorrelationId,
                            ExpirationTokenId = context.Instance.CorrelationId
                        }))
                .TransitionTo(Submitted));

            this.During(Submitted,
                 When(TimeForEposCheck.Received)
                 .PublishAsync(context => context.Init<IEposCheckMessage>(new { CorrelationId = context.Instance.CorrelationId }))
                 .Schedule(TimeForEposCheck, context => context.Init<ITimeForEposCheck>(new
                 {
                     context.Instance.CorrelationId
                 })));

            DuringAny(
              When(Expired)
              .Unschedule(TimeForEposCheck).Unschedule(ProcessExpired)
              .ThenAsync(x => Task.Run(() =>
               {
                   logger.LogWarning($"Epos Expired: {x.Instance.CorrelationId}");
               })).Finalize(),
              When(EposResponse)
              .Unschedule(TimeForEposCheck).Unschedule(ProcessExpired)
              .ThenAsync(x => Task.Run(() =>
              {
                  logger.LogWarning($"Epos Response Received: {x.Instance.CorrelationId}");
              }))
              .PublishAsync(x => x.Init<IEposOutputMessage>(new
              {
                  x.Instance.CorrelationId,
                  x.Instance.IsPdf,
                  Xml = new MemoryStream(x.Instance.XmlResponseBytes),
                  HasError = !x.Instance.IsOkey
              })).Finalize());

            SetCompletedWhenFinalized();
        }

        public State Submitted { get; private set; }

        public Event<IEposStartRequestMessage<Stream>> EposStartRequest { get; private set; }
        public Event<IEposResponseMessage> EposResponse { get; private set; }

        public Event<IExpired> Expired { get; private set; }

        public Schedule<EposState, IExpired> ProcessExpired { get; private set; }
        public Schedule<EposState, ITimeForEposCheck> TimeForEposCheck { get; private set; }

    }

    public interface ITimeForEposCheck
    {
        Guid CorrelationId { get; set; }
    }
}