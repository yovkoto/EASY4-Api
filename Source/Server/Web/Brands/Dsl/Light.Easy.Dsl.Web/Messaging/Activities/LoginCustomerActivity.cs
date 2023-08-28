namespace Light.Easy.Dsl.Web.Messaging.Activities
{
    using System;
    using System.Threading.Tasks;
    using Automatonymous;
    using GreenPipes;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Brand;
    using Light.Easy.Dsl.BusinessLogic.Abstractions;
    using Light.Easy.Dsl.Domain.Dtos.Requests;
    using Light.Easy.Dsl.Web.Messaging.StateMachines;
    using MassTransit;

    public class LoginCustomerActivity : Activity<DslState, OperationContextTyped<LoginCustomerRequestDto>>
    {
        private readonly IDslService dslService;

        public LoginCustomerActivity(IDslService dslService)
        {
            this.dslService = dslService;
        }

        public void Accept(StateMachineVisitor visitor)
        {
        }

        public async Task Execute(BehaviorContext<DslState, OperationContextTyped<LoginCustomerRequestDto>> context, Behavior<DslState, OperationContextTyped<LoginCustomerRequestDto>> next)
        {
            if (!context.TryGetPayload(out SagaConsumeContext<DslState, OperationContextTyped<LoginCustomerRequestDto>> payload))
            {
                throw new Exception("Unable to retrieve required payload for callback data.");
            }

            context.Instance.RequestDslCustomerLoginRequestId = payload.RequestId;
            context.Instance.ResponseDslCustomerLoginAddress = payload.ResponseAddress;

            context.Instance.OrderId = EposContractId.Generate(context.Data.model.Void, EEposRequestType.DslLogin);

            context.Data.model.OrderId = context.Instance.OrderId;

            var results = await this.dslService.LoginCustomer(context.Data.model);

            // Continue the saga pipeline after executing the activity
            await next.Execute(context);
        }

        public Task Faulted<TException>(BehaviorExceptionContext<DslState, OperationContextTyped<LoginCustomerRequestDto>, TException> context, Behavior<DslState, OperationContextTyped<LoginCustomerRequestDto>> next)
            where TException : Exception
        {
            return next.Faulted(context);
        }

        public void Probe(ProbeContext context)
        {
        }
    }
}
