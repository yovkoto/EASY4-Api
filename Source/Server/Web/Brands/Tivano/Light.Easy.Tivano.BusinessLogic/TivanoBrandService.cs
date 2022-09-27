namespace Light.Easy.Tivano.BusinessLogic
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Store.Web;
    using Light.Easy.Tivano.Domain.Request;
    using Light.Easy.Tivano.Domain.Response;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;

    public class TivanoBrandService : BaseService, IBrandContainerService
    {
        private readonly IBrandApiService brandApiService;
        private readonly IStoreWebService storeWebService;
        private readonly ILogger<TivanoBrandService> logger;

        public TivanoBrandService(IBrandApiService brandApiService,
         IStoreWebService storeWebService,
         ILogger<TivanoBrandService> logger)
        {
            this.storeWebService = storeWebService;
            this.logger = logger;
            this.brandApiService = brandApiService;
        }

        public async Task<AvailabilityResponseRaw> GetAvailabilityAsync(OperationContext operation)
        {
            IApiResponse<AvailabilityResponseRaw> res = await this.brandApiService.RunAsync<AvailabilityProductsResponse, AvailabilityResponseRaw>(this.PrepareRequest(new GetAvailabilityRequest(operation)));

            return res.Data;
        }

        public async Task<OrderDTO> InitiateAsync(OperationContext context)
        {
            IApiResponse<ActivationOrderPrintResponseRaw> res = await this.brandApiService.RunAsync<ActivationOrderPrintResponse, ActivationOrderPrintResponseRaw>(this.PrepareRequest(new ActivationOrderPrintRequest(context)));

            OrderDTO orderDTO = new OrderDTO();
            var model = context.Model as ProcessDTO;
            orderDTO = model.Orders[0];

            //for now no pdf response
            //apply pdf to order
            //save pdf
            //publish to journal

            return orderDTO;
        }

        // maybe we will have 
        public Task<ProcessDTO> GetCustomerAsync(OperationContext context) => throw new NotImplementedException();

        // maybe we will have 
        public Task<BrandDTO> GetPortfolioAsync(OperationContext context) => throw new NotImplementedException();
    }
}
