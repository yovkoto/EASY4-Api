namespace Light.Easy.Tivano.BusinessLogic
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Osf.BusinessLogic;
    using Light.Easy.Store.Web;
    using Light.Easy.Tivano.BusinessLogic.Abstractions;
    using Light.Easy.Tivano.Domain.Request;
    using Light.Easy.Tivano.Domain.Response;
    using Microsoft.Extensions.Logging;

    public class TivanoBrandService : BaseService, ITivanoService
    {
        private readonly IBrandApiService brandApiService;
        private readonly IStoreWebService storeWebService;
        private readonly ILogger logger;
        private readonly IBookingService bookingService;
        private readonly ICache cache;

        ContainerCache containerCache;

        public TivanoBrandService(IBrandApiService brandApiService, IStoreWebService storeWebService, ILogger<TivanoBrandService> logger, IBookingService bookingService, ICache cache)
        {
            this.brandApiService = brandApiService;
            this.storeWebService = storeWebService;
            this.logger = logger;
            this.cache = cache;
            this.bookingService = bookingService;
            this.containerCache = new ContainerCache(this.cache);
        }

        public async Task<AvailabilityResponseRaw> GetAvailabilityAsync(OperationContext operation)
        {
            IApiResponse<AvailabilityResponseRaw> res = await this.brandApiService.RunAsync<AvailabilityProductsResponse, AvailabilityResponseRaw>(this.PrepareRequest(new GetAvailabilityRequest(operation)));

            return res.Data;
        }

        public async Task<ActivationOrderPrintResponseRaw> InitiateAsync(OperationContext context)
        {
            OrderInitiateDTO model = context.Model as OrderInitiateDTO;
            var process = await this.bookingService.Initiate(model.OrderId);

            OrderDTO result = new OrderDTO()
            {
                Id = process.Current.Id
            };


            IApiResponse<ActivationOrderPrintResponseRaw> res = await this.brandApiService.RunAsync<ActivationOrderPrintResponse, ActivationOrderPrintResponseRaw>(
                this.PrepareRequest(new ActivationOrderPrintRequest(context, process)));

            OrderDTO orderDTO = new OrderDTO();


            IApiResponse<ActivationOrderPrintResponseRaw> res = await this.brandApiService.RunAsync<ActivationOrderPrintResponse, ActivationOrderPrintResponseRaw>
                (this.PrepareRequest(new ActivationOrderPrintRequest(context, process, this.containerCache)));


            ActivationOrderPrintResponseRaw resFinal = new ActivationOrderPrintResponseRaw();

            if (res.Data != null && res.Data.OrderStatus != null && !String.IsNullOrEmpty(res.Data.OrderStatus.ExternalId))
            {
                IApiResponse<ActivationOrderPrintResponseRaw> resPDF = await this.brandApiService.RunAsync<ActivationOrderPrintResponse, ActivationOrderPrintResponseRaw>
               (this.PrepareRequest(new ActivationOrderGetDocument(context, process, res.Data.OrderStatus.ExternalId)));

                if(resPDF.Data != null && resPDF.Data.Pdf.Length > 0)
                {

                var model2 = context.Model as ProcessDTO;
                orderDTO = model2.Orders[0];


                    resPDF.Data.PdfName = "tivano_auftrag_" + DateTime.Now.ToString() + ".pdf";
                    resFinal.Pdf = resPDF.Data.Pdf;
                    resFinal.PdfName = resPDF.Data.PdfName;
                }

            }
            else if (res.Data.Error != null && res.Data.Error.Item != null)
            {
                ActivationOrderPrintResponseRaw resTemp = new ActivationOrderPrintResponseRaw();
                resFinal.Error = res.Data.Error;
            }

            return resFinal;
        }

        // maybe we will have
        public Task<ProcessDTO> GetCustomerAsync(OperationContext context) => throw new NotImplementedException();

        // maybe we will have
        public Task<BrandDTO> GetPortfolioAsync(OperationContext context) => throw new NotImplementedException();

        Task<OrderDTO> IBrandContainerService.InitiateAsync(OperationContext context) => throw new NotImplementedException();

        public Task<ContractDTO> ConfirmAsync(OperationContext context) => throw new NotImplementedException();
    }
}
