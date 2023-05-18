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
    using System.Threading.Tasks;
    using System;
    using Light.Easy.Domain.Common.Enums;
    using MassTransit;
    using Light.Easy.Domain.Messaging.Services;
    using Newtonsoft.Json;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Cable.BusinessLogic.Profiles;
    using Microsoft.Extensions.Logging;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Messaging.Abstractions;
    using MassTransit.MessageData;
    using static Light.Easy.Domain.Common.Constants;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Domain.Common;

    public class CableBrandService : ICableService
    {
        readonly IBrandApiService brandApiService;
        readonly IStoreWebService storeWebService;
        readonly IBookingService bookingService;
        private readonly IBus bus;
        readonly ICache cache;
        readonly IMessageDataRepository messageDataRepository;
        readonly ILogger<CableBrandService> logger;
        private readonly JournalBusService journalService;

        public CableBrandService(IBrandApiService brandApiService,
            IStoreWebService storeWebService,
            IBus bus,
            IBookingService bookingService,
            ICache cache,
            ILogger<CableBrandService> logger)
        {
            this.brandApiService = brandApiService;
            this.storeWebService = storeWebService;
            this.bookingService = bookingService;
            this.bus = bus;
            this.cache = cache;
            this.logger = logger;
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

                await this.cache.SetObjectAsync(brand.Key, brand, (int)(DateTime.Today.AddHours(24) - DateTime.Now).TotalMinutes);
            }

            return brand;
        }

        public ApiPortfolio GetPortfolio(OperationContext context)
        {
            var prod = this.brandApiService.Run<PortfolioApiResponse, ApiPortfolio>(this.PrepareRequest(new PortfolioRequest() { Operation = context }));
            return prod.Data;
        }

        public LegacyResult GetAvailability(OperationContext context)
        {
            var prod = this.brandApiService.Run<LegacyResponse, LegacyResult>(this.PrepareRequest(context.Model as AvailabilityGetRequest));
            return prod.Data;
        }

        public LegacyResult PutAvailability(OperationContext context)
        {
            var prod = this.brandApiService.Run<LegacyResponse, LegacyResult>(this.PrepareRequest(context.Model as AvailabilityPutRequest));

            return prod.Data;
        }

        public ServiceAddresses GetAddress(OperationContextTyped<Easy.Domain.Shared.Models.Address> context)
        {
            var adr = this.brandApiService.Run<AddressResponse, ServiceAddresses>(this.PrepareRequest(new AddressRequest(context)));

            return adr.Data;
        }

        public OrderResponse GetOrdersId(OperationContext context)
        {
            var orders = this.brandApiService.Run<OrderResponseModel, OrderResponse>(this.PrepareRequest(new OrderRequest(context)));
            return orders.Data;
        }

        public IApiResponse<OrderResponse> GetDocuments(OperationContext context)
        {
            var documents = this.brandApiService
                .Run<OrderResponseModel, OrderResponse>(this.PrepareRequest(new OrderDocumentsRequest(context)));

            return documents;
        }

        public async Task<MarketablityResponseRaw> GetMarketability(OperationContext context)
        {
            var adr = this.brandApiService.Run<MarketabilityResponse, MarketablityResponseRaw>(this.PrepareRequest(new MarketabilityRequest(context)));

            return await Task.FromResult(adr.Data);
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

        public Task PublishJournalAsync(Guid contextId,
          EasyPrincipal principal,
          ERequestState status,
          EJournalType type,
          string text)
        {
            return Task.Run(() =>
            {
                this.PublishJournal(contextId, principal, status, type, text);
            });
        }

        private void PublishJournal(Guid contextId,
            EasyPrincipal principal,
            ERequestState status,
            EJournalType type,
            string text)
        {

            this.journalService.Publish(principal, new Easy.Domain.Shared.Messaging.JournalBusRequest()
            {
                Username = principal.Username,
                Container = ContainerContext.Current.Configuration.AppKey,
                Status = status,
                OperationId = contextId,
                Type = type,
                Text = text
            });
        }

        public async Task<OrderStateResponseRaw> GetOrderState(OperationContext context)
        {
            var state = this.brandApiService.Run<OrderStateResponse, OrderStateResponseRaw>(this.PrepareRequest(new OrderStateRequest(context)));
     
            return await Task.FromResult(state.Data);
        }

        public async Task<OrderDTO> InitiateAsync(OperationContext context)
        {
            ProcessDTO process = context.Model as ProcessDTO;

            OrderDTO result = new OrderDTO()
            {
                Id = process.Current.Id
            };

            this.ValidateProcess(process, context.Principal);

            process = await this.bookingService.Auto(process);

            try
            {
                var order = this.PrepareOrder(process, context.Principal);

                var ctxOrederBase = new OperationContext()
                {
                    ParentId = context.Id,
                    Model = order,
                    Principal = context.Principal,
                    Id = System.Guid.NewGuid()
                };

                var res = this.GetDocuments(ctxOrederBase);

                if (!res.Ok)
                {
                    throw new Exception($"{res.Error.Detail.Text};{res.Error.Status}");
                }

                var response = JsonConvert.DeserializeObject<OrderDocumentsBase>(res.Result.Raw);

                await this.SaveDocuments(result, context.Principal, response.OrderDocuments);
                //foreach (var file in req.OrderDocuments.Cable)
                //{
                //    byte[] bytes = Convert.FromBase64String(file.Data);

                //    string fileName = $"{DateTime.Now.ToString(Defaults.UniqueDateTime)}_{file.Filename}";

                //    fileNames += fileName;

                //    await bus.Publish<IBlobFileUploadRequest>(new
                //    {
                //        ContainerName = BlobContainers.Contracts,
                //        BlobName = fileName,
                //        ContentType = "application/pdf",
                //        Data = bytes
                //    });

                //    var sendOrderDocuments = new SendOrderDocumentsResponseItem()
                //    {
                //        Pdf = await this.messageDataRepository.PutBytes(bytes),
                //        FileName = $"{fileName}"
                //    };

                //    sendBack.Add(sendOrderDocuments);

                //    currentOrder = await this.bookingService.AddDocumentToOrderAsync(new AddDocumentToOrder()
                //    {
                //        orderId = currentOrder.Id,
                //        document = new Easy.Domain.Shared.Models.Document
                //        {
                //            Name = sendOrderDocuments.FileName,
                //            Type = EDocumentType.contract | EDocumentType.contractsummary,
                //            Content = file.Data,
                //            ContentType = "application/pdf"
                //        },
                //        username = context.Principal.Username
                //    });
                //}
            }
            catch (Exception ex)
            {
                this.logger.LogError($"Problem with init Order:{context.Id}{ex.Message}/{ex}");

                await this.PublishJournalAsync(context.Id,
                    context.Principal,
                    ERequestState.failed,
                    EJournalType.exception,
                    $"error{context.Id}{ex.Message}/{ex}");

                // will create an EBE 
                throw ex;
            }

            return result;
        }

        OrderBase PrepareOrder(ProcessDTO process, EasyPrincipal principal)
        {
            var orderBase = KabelOrderHelper.PrepareOrderRawFromProcessDTO(process, principal);

            var availabilityResponse = KabelOrderHelper.SyncAvailability(process, this);

            KabelOrderHelper.PrepareOrderSelectionPortfolio(orderBase, process, availabilityResponse);

            KabelOrderHelper.ApplyDeliveryInfo(orderBase, process);

            KabelOrderHelper.ApplyConsents(orderBase, process);

            return orderBase;
        }

        async Task SaveDocuments(OrderDTO target,
            EasyPrincipal principal,
            OrderDocuments documents)
        {
            if (target.Documents == null)
                target.Documents = new System.Collections.Generic.List<DocumentDTO>();

            foreach (var file in documents.Cable)
            {
                string fileName = $"{DateTime.Now.ToString(Defaults.UniqueDateTime)}_{file.Filename}";

                await bus.Publish<IBlobFileUploadRequest>(new
                {
                    ContainerName = BlobContainers.Contracts,
                    BlobName = fileName,
                    ContentType = "application/pdf",
                    Data = Convert.FromBase64String(file.Data)
                });

                await this.bookingService.AddDocumentToOrderAsync(new AddDocumentToOrder()
                {
                    orderId = target.Id,
                    document = new Easy.Domain.Shared.Models.Document
                    {
                        Name = file.Filename,
                        Type = EDocumentType.contract | EDocumentType.contractsummary,
                        Content = file.Data,
                        ContentType = "application/pdf"
                    },
                    username = principal.Username
                });

                target.Documents.Add(new DocumentDTO()
                {
                    Name = file.Filename,
                    Content = file.Data
                });
            }
        }

        public async Task<ContractDTO> ConfirmAsync(OperationContext context)
        {
            return null;
        }

        private void ValidateProcess(ProcessDTO process,
            EasyPrincipal user)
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
    }
}
