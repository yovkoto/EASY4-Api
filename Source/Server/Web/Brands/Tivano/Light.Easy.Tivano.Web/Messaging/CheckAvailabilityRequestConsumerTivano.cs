namespace Light.Easy.Tivano.Web.Messaging
{
    using AutoMapper;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models.CheckAvailability;
    using Light.Easy.Gateway.Domain.Address.Messages;
    using Light.Easy.Tivano.BusinessLogic;
    using Light.Easy.Tivano.BusinessLogic.Abstractions;
    using MassTransit;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class CheckAvailabilityRequestConsumerTivano : IConsumer<TivanoAvailabilityRequestSAGA>
    {
        private readonly IBrandContainerService brandService;
        private readonly IBus bus;
        private readonly IMapper mapper;

        public CheckAvailabilityRequestConsumerTivano(IBrandContainerService brandService, IBus bus, IMapper mapper)
        {
            this.brandService = brandService;
            this.bus = bus;
            this.mapper = mapper;
        }


        public async Task Consume(ConsumeContext<TivanoAvailabilityRequestSAGA> context)
        {
            OperationContext operationContext = new OperationContext();
            operationContext.Model = context.Message.Address;
            operationContext.Id = Guid.NewGuid();

            var res = await ((TivanoBrandService)this.brandService).GetAvailabilityAsync(operationContext);
            AvailabilityCombinedBrand availabilityCombinedBrand = new AvailabilityCombinedBrand();
            availabilityCombinedBrand.Status = ERequestStatus.Done;
            availabilityCombinedBrand.Key = BrandKeys.Tivano;
            availabilityCombinedBrand.Products = new List<AvailabilityProduct>();
            availabilityCombinedBrand.Products = res.productsWithDetails
                    .Select(x => new AvailabilityProduct()
                    {
                        ProductId = x.id,
                        TivanoProperties = x
                    }).ToList();


            var message = new AvailabilityGetSingleResponse()
            {
                CorrelationId = context.Message.CorrelationId,
                Microservice = BrandKeys.Tivano,
                ResponseData = availabilityCombinedBrand
            };

            await this.bus.Publish(message);
        }
    }
}
