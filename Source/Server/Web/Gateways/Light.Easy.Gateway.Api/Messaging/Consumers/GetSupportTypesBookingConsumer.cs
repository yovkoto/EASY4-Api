namespace Light.Easy.Gateway.Api.Messaging.Consumers
{
    using GreenPipes;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Gateway.Domain.Support.Messages;
    using MassTransit;
    using MassTransit.ConsumeConfigurators;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class GetSupportTypesBookingConsumerDefinition : MassTransit.Definition.ConsumerDefinition<GetSupportTypesBookingConsumer>
    {
        const int RetryCount = 3;
        const int RetryInterval = 3_000;
        const int ThreadsCount = 3;

        public GetSupportTypesBookingConsumerDefinition()
        {
            EndpointName = "get-support-types-booking";
            ConcurrentMessageLimit = ThreadsCount;
        }

        protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<GetSupportTypesBookingConsumer> consumerConfigurator)
        {
            endpointConfigurator.UseMessageRetry(r => r.Interval(RetryCount, RetryInterval));

            base.ConfigureConsumer(endpointConfigurator, consumerConfigurator);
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
            //  try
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
