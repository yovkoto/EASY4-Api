<<<<<<< HEAD:Source/Server/Light.Easy.Web.Store/Consumers/ScheduleRequestState.cs
﻿namespace Light.Easy.Domain.Messaging.State
{
    using Automatonymous;
=======
﻿namespace Light.Easy.Web.Store.Consumers.Schedule
{
    using Automatonymous;
    using Light.Easy.Domain.Messaging.Requests.Brand;
>>>>>>> 29cc605e94c4da19b1d2b90586f779450cea4f54:Source/Server/Light.Easy.Web.Store/Consumers/Schedule/ScheduleBrandRequestStateMachine.cs
    using MassTransit;
    using Light.Easy.Domain.Messaging.Abstractions;
    using System;

    public class ScheduleRequestState : // TODO check do you need to rename
        MassTransitStateMachine<ScheduleRequest>  
    {
        public State Scheduling { get; }

        public Event<IStartScheduleRequest> StartScheduling { get; }

        public Event<IEndScheduleRequest> EndScheduling { get; }

        public Event<IRequestExpired> RequestExpired { get; }

        public Schedule<ScheduleRequest, IRequestExpired> BrandRequestExpired { get; }

        public ScheduleRequestState()
        {
            InstanceState(x => x.CurrentState, this.Scheduling);

            Event(() => this.StartScheduling, x => x.CorrelateById(m => m.Message.ScheduleId));

            Event(() => this.EndScheduling, x => x.CorrelateById(m => m.Message.ScheduleId));

            Event(() => this.RequestExpired, x => x.CorrelateById(m => m.Message.ScheduleId));

            Schedule(() => this.BrandRequestExpired, x => x.ExpirationTokenId, x => x.Delay = TimeSpan.FromSeconds(5));

            Initially(
                When(this.StartScheduling)
                    .Then(x =>
                    {
                        x.Instance.CorrelationId = x.Data.ScheduleId;
                        x.Instance.RequestId = x.Data.RequestId;
                        x.Instance.RequestListenerId = x.Data.RequestListenerId;
                    })
                    .Schedule(this.BrandRequestExpired,
                            context => context.Init<IRequestExpired>(new
                            {
                                ScheduleId = context.Instance.CorrelationId,
                                context.Data.RequestId,
                                context.Data.RequestListenerId
                            }))
                    .TransitionTo(this.Scheduling)
                );

            During(this.Scheduling,
                When(this.RequestExpired)
                    .Then(x => Console.WriteLine($"Time is up: {x.Data.RequestId}"))
                    .PublishAsync(x => x.Init<IExipireRequestInListener>(new
                    {
                        ScheduleId = x.Instance.CorrelationId,
                        x.Data.RequestId,
                        x.Data.RequestListenerId
                    }))
                    .Finalize(),

                When(this.EndScheduling)
                    .Then(x => Console.WriteLine($"End scheduling: {x.Data.RequestId}"))
                    .Finalize());

            SetCompletedWhenFinalized();
        }
    }
}
