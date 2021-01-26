namespace Light.Easy.Products.Gateway.StateMachines
{
    using Automatonymous;
    using MassTransit;
    using System;
    using System.Threading.Tasks;

    public class ScheduleBrandRequestStateMachine :
        MassTransitStateMachine<ScheduleBrandRequest>
    {
        public State Scheduling { get; }


        public Event<IStartScheduleRequest> StartScheduling { get; }
        public Event<IEndScheduleRequest> EndScheduling { get; }
        public Event<IBrandRequestExpired> RequestExpired { get; }

        public Schedule<ScheduleBrandRequest, IBrandRequestExpired> BrandRequestExpired { get; }


        public ScheduleBrandRequestStateMachine()
        {
            InstanceState(x => x.CurrentState, this.Scheduling);

            Event(() => this.StartScheduling, x => x.CorrelateById(m => m.Message.ScheduleId));
            Event(() => this.EndScheduling, x => x.CorrelateById(m => m.Message.ScheduleId));
            Event(() => this.RequestExpired, x => x.CorrelateById(m => m.Message.ScheduleId));

            Schedule(() => this.BrandRequestExpired, x => x.ExpirationTokenId, x => x.Delay = TimeSpan.FromMilliseconds(2000));

            Initially(
                When(this.StartScheduling)
                    .Then(x =>
                    {
                        //Task.Run(() =>
                        //{
                            x.Instance.CorrelationId = x.Data.ScheduleId;
                            x.Instance.BrandRequestId = x.Data.BrandRequestId;
                            x.Instance.BrandRequestListenerId = x.Data.BrandRequestListenerId;
                        //});
                    })
                    .Schedule(this.BrandRequestExpired,
                            async context => await context.Init<IBrandRequestExpired>(new
                                {
                                    ScheduleId = context.Instance.CorrelationId,
                                    context.Data.BrandRequestId,
                                    context.Data.BrandRequestListenerId
                                }))
                    .TransitionTo(this.Scheduling)
                );

            During(this.Scheduling,
                When(this.RequestExpired)
                    .Then(x =>  Console.WriteLine($"Time is up: {x.Data.BrandRequestId}"))
                    .PublishAsync(x => x.Init<IExipireBrandRequestInListener>(new
                    {
                        ScheduleId = x.Instance.CorrelationId,
                        x.Data.BrandRequestId,
                        x.Data.BrandRequestListenerId
                    }))
                    .Finalize(),

                When(this.EndScheduling)
                    //.Then(x => Console.WriteLine($"End scheduling: {x.Data.BrandRequestId}"))
                    .Finalize());

            SetCompletedWhenFinalized();
        }
    }
}
