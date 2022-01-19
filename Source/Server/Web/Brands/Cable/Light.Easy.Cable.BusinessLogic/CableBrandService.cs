namespace Light.Easy.Cable.BusinessLogic
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Store.Web;
    using Light.Easy.Cable.Domain.Model;
    using Light.Easy.Cable.Domain.Request;
    using Light.Easy.Cable.Domain.Response;
    using Light.Easy.Web.Otelo.Domain.Response;
    using System.Threading.Tasks;
    using System;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Microsoft.Extensions.Logging;
    using Light.Easy.Domain.Shared.Error;
    using static Light.Easy.Domain.Common.Constants;
    using Light.Easy.Domain.Messaging.Abstractions;
    using System.Linq;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using MassTransit;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Messaging.Services;
    using AutoMapper;
    using System.Collections.Generic;
    using Microsoft.AspNetCore.Http;
    using System.Security.Claims;
    using Newtonsoft.Json;
    using static Light.Easy.Cable.Domain.Model.OrderBase;

    public class CableBrandService : ICableService
    {
        readonly IBrandApiService brandApiService;
        readonly IStoreWebService storeWebService;
        private readonly IBookingService bookingService;
        private readonly IBus bus;
        readonly ICache cache;
        private readonly ILogger<CableBrandService> logger;
        private readonly IMapper mapper;
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly JournalBusService journalService;

        public CableBrandService(IBrandApiService brandApiService, IStoreWebService storeWebService, IBookingService bookingService, IBus bus, ICache cache,
            ILogger<CableBrandService> logger, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            this.brandApiService = brandApiService;
            this.storeWebService = storeWebService;
            this.bookingService = bookingService;
            this.bus = bus;
            this.cache = cache;
            this.logger = logger;
            this.mapper = mapper;
            this.httpContextAccessor = httpContextAccessor;
            this.journalService = new JournalBusService(this.bus);
        }

        public async Task<BrandDTO> GetPortfolioAsync(OperationContext context)
        {
            BrandDTO brand = new BrandDTO() { Id = ContainerContext.Current.Configuration.AppKey };

            brand = await this.cache.GetObjectAsync<BrandDTO>(brand);

            if (brand == null)
            {
                brand = this.storeWebService.GetBrandPortfolio(ContainerContext.Current.Configuration.AppKey);

                var prod = this.brandApiService.Run<PortfolioResponse, PortfolioRoot>(this.PrepareRequest(new PortfolioRequest() { Operation = context }));

                await this.cache.SetObjectAsync(brand.Key, brand);
            }

            return brand;
        }

        public ApiPortfolio GetPortfolio(OperationContext context)
        {
            var prod = this.brandApiService.Run<PortfolioApiResponse, ApiPortfolio>(this.PrepareRequest(new PortfolioRequest() { Operation = context }));
            return prod.Data;
        }
        public ServiceAddresses GetAddress(OperationContextTyped<Easy.Domain.Shared.Models.Address> context)
        {
            var adr = this.brandApiService.Run<AddressResponse, ServiceAddresses>(this.PrepareRequest(new AddressRequest(context)));

            return adr.Data;
        }

        public OrderResponse GetOrdersId(OperationContextTyped<ProcessDTO> context)
        {
            context.Unwrap();
            var orderBase = new OrderBase()
            {
                order = JsonConvert.DeserializeObject<Domain.Model.OrderBase.Order>(context.model.Orders[0].SupportData.ToString())
            };

            var orders = this.brandApiService.Run<OrderResponseModel, OrderResponse>(new OrderRequest(new OperationContext() { Model = orderBase }));
            return orders.Data;
        }
        public Marketability GetMarketability(OperationContext context)
        {
            var adr = this.brandApiService.Run<MarketabilityResponse, Marketability>(this.PrepareRequest(new MarketabilityRequest(context)));

            return adr.Data;
        }

        public DocumentDTO ContractSummary(OperationContext context)
        {
            var prod = this.brandApiService.Run<ContractSummaryResponse, Domain.Model.ContractSummary>(this.PrepareRequest(new ContractSummaryRequest(context)));

            return new DocumentDTO();
        }

        /// <summary>
        /// Dummy method for further development
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        IApiRequest PrepareRequest(IApiRequest request)
        {
            return request;
        }

        public Task<ProcessDTO> GetCustomerAsync(OperationContext context) => throw new NotSupportedException(); // We dont have get customer for cable

        /// <summary>
        /// We need to make a Print call to Cable.API here
        /// </summary>
        /// <param name="context"></param>
        /// <param name="addr"></param>
        /// <returns></returns>
        public async Task<OrderDTO> InitiateAsync(OperationContext context)
        {
            ProcessDTO process = context.Model as ProcessDTO;
 
            this.ValidateProcess(process, context.Principal);

            process = await this.bookingService.Auto(process);


            OrderDTO currentOrder = process.Orders[0]; //await this.bookingService.GetOrderAsync(model.id);

            currentOrder.Customer = process.Customer;

            Order order = JsonConvert.DeserializeObject<Order>(currentOrder.SupportData.ToString());
            var orderBase = new OrderBase();
            orderBase.order = order;

            IApiResponse<OrderResponse> result = this.brandApiService.Run<OrderResponseModel, OrderResponse>(this.PrepareRequest(new OrderRequest(new OperationContext() { Model = orderBase })));
            if (!result.Ok)
            {
                throw new EasyException(ErrorCodes.Booking.InitiateFailed, result.Error);
            }


            IRequestClient<IBlobFileUploadRequest> client = this.bus.CreateRequestClient<IBlobFileUploadRequest>();
            var req = JsonConvert.DeserializeObject<OrderDocumentsBase>(result.Result.Raw);
            var files = req.orderDocuments.cable;
            foreach (var file in files)
            {
                byte[] bytes = Convert.FromBase64String(file.data);

                using RequestHandle<IBlobFileUploadRequest> request = client.Create(new
                {
                    ContainerName = BlobContainers.Contracts,
                    BlobName = $"{context.Id}_{file.filename}",
                    ContentType = "application/pdf",
                    Data = bytes
                });

                try
                {
                    Response<IBlobFileUploadResponse<string>> response = await request.GetResponse<IBlobFileUploadResponse<string>>();
                    string savedId = response.Message.Id;
                }
                catch (Exception e)
                {
                    this.logger.LogError(e.ToString());
                }
            }
            /*
            // append info to document
            resultDocument.Data.Name = $"{ContainerContext.Current.Configuration.AppKey}-{model.ActivationType}-{context.Principal.Identity.Name}-{DateTime.Now.ToString(Defaults.UniqueDateTime)}.pdf";
            resultDocument.Data.Type = EDocumentType.contract | EDocumentType.contractsummary;

            IRequestClient<IBlobFileUploadRequest> client = this.bus.CreateRequestClient<IBlobFileUploadRequest>();
            byte[] bytes = Convert.FromBase64String(resultDocument.Data.Content);

            using RequestHandle<IBlobFileUploadRequest> request = client.Create(new
            {
                ContainerName = BlobContainers.Contracts,
                BlobName = resultDocument.Data.Name,
                ContentType = "application/pdf",
                Data = bytes
            });

            try
            {
                Response<IBlobFileUploadResponse<string>> response = await request.GetResponse<IBlobFileUploadResponse<string>>();
                string savedId = response.Message.Id;
            }
            catch (Exception e)
            {
                this.logger.LogError(e.ToString());
            }

            try
            {
                currentOrder = await this.bookingService.AddDocumentToOrderAsync(new AddDocumentToOrder()
                {
                    orderId = model.Id,
                    document = resultDocument.Data,
                    username = context.Principal.Username
                });

                // for easy3 we have to deliver the document as base64
                DocumentDTO doc = currentOrder.Documents.Where(x => x.Name == resultDocument.Data.Name).FirstOrDefault();
                doc.content = resultDocument.Data.Content;
                currentOrder.Documents = new System.Collections.Generic.List<DocumentDTO>()
                {
                    doc
                };
            }
            catch (Exception e)
            {
                throw new EasyException(ErrorCodes.Booking.DocumentOrder, e);
            }

            await this.bookingService.AddContractToOrderAsync(currentOrder, (c) =>
            {
                c.RemoteProcessId = result.Data.ProcessId;
                // c.Msisdn = model.Config.Msisdn;
            });

            currentOrder.Products = null;

            await this.PublishJournalAsync(context, ERequestState.done, EJournalType.bookingPrint, $"{currentOrder.ActivationType}/{model.Config.Msisdn}");
         */

            return currentOrder;
        }

        public Task<ContractDTO> ConfirmAsync(OperationContext context) => throw new NotImplementedException(); // TODO implement

        private void ValidateProcess(ProcessDTO process, EasyPrincipal user) // TODO additonal validations here ?
        {
            process.Created = DateTime.Now;
            process.Creator = user.Identity.Name;

            if (process.Orders != null)
            {
                process.Orders.ForEach(x =>
                {
                    x.Created = DateTime.Now;
                    x.Creator = user.Identity.Name;
                });
            }
        }

        private Task PublishJournalAsync(OperationContext context,
          ERequestState status,
          EJournalType type,
          string text)
        {
            return Task.Run(() =>
            {
                this.PublishJournal(context, status, type, text);
            });
        }

        private void PublishJournal(OperationContext context,
            ERequestState status,
            EJournalType type,
            string text)
        {

            this.journalService.Publish(context.Principal, new Easy.Domain.Shared.Messaging.JournalBusRequest()
            {
                Username = context.Principal.Username,
                Container = ContainerContext.Current.Configuration.AppKey,
                Status = status,
                OperationId = context.Id,
                Type = type,
                Text = text
            });
        }

        //private IApiResponse<OrderInitiated> ActivationIntiate(OperationContext operation)
        //{
        //    OrderDTO data = operation.Model as OrderDTO;

        //    AuthToken token = null;

        //    if (data.ActivationType == EActivationType.updateContract
        //        || data.ActivationType == EActivationType.belatedPorting
        //        || data.ActivationType == EActivationType.bookService
        //        || data.ActivationType == EActivationType.removeService)
        //    {
        //        Task<AuthToken> t = this.tokenRepository.Get(operation.Clone(new Easy.Domain.Shared.Models.CustomerLogin() { Username = data.Config.Msisdn }));
        //        t.Wait();
        //        token = t.Result;
        //    }

        //    ActivationInitiateRequest request = new ActivationInitiateRequest(operation, this.dealerCache.epmPortfolio, data.Customer);

        //    return this.brandApiService.Run<ActivationInitiateResponse, OrderInitiated>(this.PrepareRequest(request, token));
        //}

    }
}
