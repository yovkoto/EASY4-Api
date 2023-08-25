//namespace Light.Easy.Dsl.Web.Messaging.Consumers
//{
//    using System.Threading.Tasks;
//    using Light.Easy.Dsl.BusinessLogic.Abstractions;
//    using Light.Easy.Dsl.Domain.Dtos.Requests;
//    using MassTransit;

//    public class LoginCustomerRequestConsumer : IConsumer<LoginCustomerRequestDto>
//    {
//        private readonly IDslService dslService;

//        public LoginCustomerRequestConsumer(IDslService dslService)
//        {
//            this.dslService = dslService;
//        }

//        public async Task Consume(ConsumeContext<LoginCustomerRequestDto> context)
//        {
//            // TODO: implement it
//            var results = await this.dslService.LoginCustomer(context.Message);

//            await context.RespondAsync(context.Message);
//        }
//    }
//}
