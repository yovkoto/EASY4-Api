namespace Light.Easy.Gateway.Api.Messaging.Consumers
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Domain.Shared.Messaging.Consumers;
    using Light.Easy.Gateway.Domain.Support.Messages;
    using MassTransit;
    using System.Linq;
    using System.Threading.Tasks;

    public class GetSupportTypesBookingConsumerDefinition : BaseConsumerDefinition<GetSupportTypesBookingConsumer>
    {
        public GetSupportTypesBookingConsumerDefinition()
            : base("get-support-types-booking")
        {
        }
    }

    public class GetSupportTypesBookingConsumer : IConsumer<GetTypesRequest>
    {
        private readonly IBookingService bookingService;

        public GetSupportTypesBookingConsumer(IBookingService bookingService)
        {
            this.bookingService = bookingService;
        }

        public async Task Consume(ConsumeContext<GetTypesRequest> context)
        {
            // try
            //  {
            var resAct = this.bookingService.GetActivationTypes();
            var resBusiness = this.bookingService.GetBysinessCaseTypes();
            var resPort = this.bookingService.GetPortationTypes();

            // }
            //  catch (Exception e)
            //  {
            //   throw new EasyException(ErrorCodes.Container.Epm.GetTypesFailed);
            // }
            await context.RespondAsync<IGetSupportTypesResponse>(new
            {
                context.Message.CorrelationId,
                ResponseTypeFromService = new GetTypesResponse
                {
                    ActivationType = resAct.Select(x => new Easy.Domain.Shared.Models.ListBase<int>() { Id = x.Id, Name = x.Name }),
                    BusinessCase = resBusiness.Select(x => new Easy.Domain.Shared.Models.ListBase<int>() { Id = x.Id, Name = x.Name }),
                    PortationType = resPort.Select(x => new Easy.Domain.Shared.Models.ListBase<int>() { Id = x.Id, Name = x.Name })
                }
            });
        }
    }
}
