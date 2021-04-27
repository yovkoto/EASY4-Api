namespace Light.Easy.Epos.Web.Messaging
{
    using Automatonymous;
    using Light.Easy.Epos.Domain.Configuration;
    using Light.Easy.Epos.Domain.Messaging;
    using MassTransit;
    using MassTransit.Saga;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using System;
    using System.IO;

    public class EposState : IEposRequest, SagaStateMachineInstance
    {
        public string CurrentState { get; set; }

        public string OrderId { get; set; }

        public Guid CorrelationId { get; set; }

        public MessageData<Stream> XmlStream { get; set; }

        public Domain.RequestSettings Settings { get; set; }
    }

    public class EposStateMachine : MassTransitStateMachine<EposState>
    {
        public EposStateMachine(ILogger<EposStateMachine> logger, IOptions<EposSettings> settings)
        {
            InstanceState(x => x.CurrentState);

            Event(() => this.EposStartRequest, x => x.CorrelateBy(x => x.OrderId, x => x.Message.OrderId));

            Event(() => this.EposResponse, x => x.CorrelateBy(x => x.OrderId, x => x.Message.OrderId));

            Initially(
                        When(EposStartRequest)
                            .Then(async x =>
                            {
                                logger.LogInformation($"Start epos request: ({x.Instance.CorrelationId}, {x.Instance.OrderId})");

                                x.Instance.OrderId = x.Data.OrderId;
                                x.Instance.Settings = x.Data.Settings;

                                await x.Publish<IEposRequest>(new
                                {
                                    OrderId = x.Data.OrderId,
                                    Settings = x.Data.Settings,
                                    CorrelationId = x.Instance.CorrelationId,
                                    XmlStream = x.Data.XmlStream
                                });
                            })
                        .TransitionTo(Submitted));

            During(Submitted,
                When(EposResponse)
                .Then(x =>
                {
                    logger.LogInformation($"Recieved epos response: ({x.Instance.CorrelationId})");
                    // TODO What we do HERE ?
                }).If(c => settings.Value.CopyResponseFiles, c => c.PublishAsync(context =>
                 context.Init<ISaveToFtp>(new
                 {
                     context.Instance.CorrelationId,
                     context.Data.XmlStream
                 })))
                .Finalize());

            SetCompletedWhenFinalized();
        }

        public State Submitted { get; private set; }

        public Event<IEposStartRequest> EposStartRequest { get; private set; }

        public Event<IEposResponse> EposResponse { get; private set; }
    }
}
