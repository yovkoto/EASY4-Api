namespace Light.Easy.Tivano.Web.Messaging.Consumers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using AutoMapper;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Messaging.Models;
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Messaging.Responses;
    using Light.Easy.Domain.Security;
    using Light.Easy.Tivano.BusinessLogic;
    using MassTransit;
    using Microsoft.Extensions.Logging;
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
            this.Log(context);

            AvailabilityBrand brand = new AvailabilityBrand(BrandKeys.Tivano)
            {
                CorrelationId = context.Message.CorrelationId,
            };

            try
            {
                OperationContext operationContext = new OperationContext();
                operationContext.Model = context.Message.Address;
                operationContext.Id = Guid.NewGuid();
                operationContext.Principal = EasyPrincipal.FromToken(context.Message.Token);

                var res = await ((TivanoBrandService)this.brandService).GetAvailabilityAsync(operationContext);

                brand.Products = res.ProductsWithDetails.Select(x =>
                {
                    var properties = new Dictionary<string, object>
                    {
                        ["regioCode"] =
                            x.basePrice?.usedsku != null && x.basePrice.usedsku.Count > 0
                                ? x.basePrice.usedsku[0]
                                : null,
                        ["properties"] = x.Properties
                    };

                    return new AvailabilityProduct { Id = x.id, Properties = properties };
                }).ToList();
            }
            catch (Exception ex)
            {
                brand.Error = new Easy.Domain.Shared.Error.EasyException(ErrorCodes.Internal.AvailabilityFailed, ex).ToApiError();
            }

            await this.bus.Publish(brand);
        }
    }
}
