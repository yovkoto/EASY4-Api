namespace Light.Easy.Fibre.Web.Messaging.Consumers
{
    using AutoMapper;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Messaging.Models;
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Messaging.Responses;
    using Light.Easy.Domain.Security;
    using Light.Easy.Fibre.BusinessLogic.Clients;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class AvailabilityRequestConsumer : RequestConsumerBase<AvailabilityRequestHook>, IConsumer<AvailabilityRequestHook>
    {
        private readonly IBrandContainerService brandService;
        private readonly IBus bus;
        private readonly IMapper mapper;
        private readonly ILogger logger;

        public AvailabilityRequestConsumer(ILogger<AvailabilityRequestConsumer> logger, IBrandContainerService brandService, IBus bus, IMapper mapper)
            : base(logger)
        {
            this.brandService = brandService;
            this.bus = bus;
            this.mapper = mapper;
            this.logger = logger;
        }

        public new async Task Consume(ConsumeContext<AvailabilityRequestHook> context)
        {
            Log(context);

            AvailabilityBrand brand = new AvailabilityBrand(BrandKeys.Tivano);

            try
            {
                OperationContext operationContext = new OperationContext();
                operationContext.Model = context.Message.Address;
                operationContext.Id = Guid.NewGuid();

                var res = await ((TivanoBrandServiceClient)brandService).GetAvailabilityAsync(operationContext);

                brand.Products = res.ProductsWithDetails
                    .Select(x => new AvailabilityProduct()
                    {
                        Id = x.id,
                        Properties = x.Properties
                    }).ToList();
            }
            catch (Exception ex)
            {
                brand.Error = new Easy.Domain.Shared.Error.EasyException(ErrorCodes.Internal.AvailabilityFailed, ex).ToApiError();
            }

            await bus.Publish(brand);
        }
    }
}
