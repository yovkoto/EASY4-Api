namespace Light.Easy.Dsl.Web.Messaging.Activities
{
    using System;
    using System.Threading.Tasks;
    using Automatonymous;
    using GreenPipes;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Dsl.BusinessLogic.Abstractions;
    using Light.Easy.Dsl.Web.Messaging.StateMachines;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;

    // todo: (sm 2023-10-14) maybe not needed
    /*
    public class LoginCustomerActivity : Activity<DslState, OperationContextTyped<CustomerLogin>>
    {
        private readonly IDslService dslService;

        public LoginCustomerActivity(IDslService dslService)
        {
            this.dslService = dslService;
        }

        public void Accept(StateMachineVisitor visitor)
        {
        }

        public async Task Execute(BehaviorContext<DslState, OperationContextTyped<CustomerLogin>> context, Behavior<DslState, OperationContextTyped<CustomerLogin>> next)
        {
            if (context.TryGetPayload(out SagaConsumeContext<DslState, OperationContextTyped<CustomerLogin>> payload))
            {
                context.Instance.RequestDslCustomerLoginRequestId = payload.RequestId;
                context.Instance.ResponseDslCustomerLoginAddress = payload.ResponseAddress;
            }

            string orderId = await this.dslService.LoginCustomer(context);

            context.Instance.OrderId = orderId;

            // Continue the saga pipeline after executing the activity
            await next.Execute(context);
        }

        public Task Faulted<TException>(BehaviorExceptionContext<DslState, OperationContextTyped<CustomerDTO>, TException> context, Behavior<DslState, OperationContextTyped<CustomerDTO>> next)
            where TException : Exception
        {
            return next.Faulted(context);
        }

        public void Probe(ProbeContext context)
        {
        }
    }
    */
}
