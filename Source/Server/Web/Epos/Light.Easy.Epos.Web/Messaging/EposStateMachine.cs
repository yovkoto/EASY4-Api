namespace Light.Easy.Epos.Web.Messaging
{
    using Automatonymous;
    using Light.Easy.Epos.Domain.Configuration;
    using Light.Easy.Epos.Domain.Messaging;
    using MassTransit;
    using MassTransit.Saga;
    using Microsoft.Extensions.Logging;
    using System;
    using System.IO;

    public class EposState : IEposRequest, SagaStateMachineInstance
    {
        public string CurrentState { get; set; }

        public string OrderId { get; set; }

        public MessageData<Stream> XmlStream { get; set; }

        public Domain.RequestSettings Settings { get; set; }

        public Guid CorrelationId { get; set; }
    }

    public class EposStateMachine : MassTransitStateMachine<EposState>
    {
        public EposStateMachine(ILogger<EposStateMachine> logger, EposSettings settings)
        {
            InstanceState(x => x.CurrentState);

            Event(() => EposRequest, e => e
               .CorrelateBy((instance, context) => instance.OrderId == context.Message.OrderId)
                .SelectId(x => Guid.NewGuid()));

            Event(() => this.EposResponse, x => x.CorrelateById(m => m.Message.CorrelationId));

            Initially(
                        When(EposRequest)
                            .Then(x =>
                            {
                                logger.LogInformation($"Start epos request: ({x.Instance.CorrelationId})");

                                x.Instance.OrderId = x.Data.OrderId;
                                x.Instance.Settings = x.Data.Settings;
                                x.Instance.CorrelationId = x.Data.CorrelationId;
                            })
                        .TransitionTo(Submitted));
            During(Submitted,
                When(EposResponse)
                .Then(async x =>
                {
                    logger.LogInformation($"Recieved epos response: ({x.Instance.CorrelationId})");
                    x.Instance.Settings.Callback(await x.Data.XmlStream.Value);
                }).If(c => settings.CopyResponseFiles, c => c.PublishAsync(context =>
                 context.Init<ISaveToFtp>(new
                 {
                     context.Instance.CorrelationId,
                     context.Data.XmlStream
                 })))
                .Finalize());

            SetCompletedWhenFinalized();
        }

        public State Submitted { get; private set; }

        public Event<IEposRequest> EposRequest { get; private set; }

        public Event<IEposResponse> EposResponse { get; private set; }
    }
}
