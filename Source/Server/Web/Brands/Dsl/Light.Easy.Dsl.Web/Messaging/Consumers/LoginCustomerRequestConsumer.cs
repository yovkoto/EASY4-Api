namespace Light.Easy.Dsl.Web.Messaging.Consumers
{
    using System.Threading.Tasks;
    using Light.Easy.Dsl.BusinessLogic.Abstractions;
    using Light.Easy.Dsl.Domain.Dtos.Requests;
    using Light.Easy.Dsl.Domain.Dtos.Responses;
    using MassTransit;

    public class LoginCustomerRequestConsumer : IConsumer<LoginCustomerRequestDto>
    {
        private readonly IDslService dslService;

        public LoginCustomerRequestConsumer(IDslService dslService)
        {
            this.dslService = dslService;
        }

        public async Task Consume(ConsumeContext<LoginCustomerRequestDto> context)
        {
            var results = this.dslService.LoginCustomer(context.Message);
            // TODO: implement it
            await context.RespondAsync<LoginCustomerResponseDto>(new
            {
            });
        }
    }
}
