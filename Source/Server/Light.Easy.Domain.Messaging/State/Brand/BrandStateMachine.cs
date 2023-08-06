namespace Light.Easy.Domain.Messaging.State.Brand
{
    using Automatonymous;

    public class BrandStateMachine :
        MassTransitStateMachine<Brand>
    {
        public State Sended { get; }

        public State Pended { get; }

        public State Completed { get; }

        // public Event<IBrandRequestSended> RequestSended { get; }

        // public Event<IBrandResponseSended>

        public BrandStateMachine()
        {
            this.InstanceState(x => x.CurrentState, this.Sended, this.Pended, this.Completed);

            // Event(() => this.RequestSended, x => x.CorrelateById(m => m.Message.BrandRequestId));

            // Initially(
            //    When(this.RequestSended)
            //        .Then(context =>
            //        {
            //            context.Instance.CorrelationId = context.Data.BrandRequestId;
            //            context.Instance.BrandRequestListenerId = context.Data.BrandRequestListenerId;
            //        })
            //        .TransitionTo(this.Pended)
            // );

            // During(this.Pended,
            //    When())
        }
    }
}
