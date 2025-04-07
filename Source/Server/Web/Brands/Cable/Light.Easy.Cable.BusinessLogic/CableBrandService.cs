namespace Light.Easy.Cable.BusinessLogic
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Cable.Domain.Model;
    using Light.Easy.Cable.Domain.Request;
    using Light.Easy.Cable.Domain.Response;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Messaging.Abstractions;
    using Light.Easy.Domain.Messaging.Responses;
    using Light.Easy.Domain.Messaging.Services;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models.CheckAvailability;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.Support.Abstractions;
    using Light.Easy.Web.Support.Domain.Models;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;

    public class CableBrandService : ICableService
    {
        private readonly IBrandApiService brandApiService;
        private readonly IStoreWebService storeWebService;
        private readonly IBookingService bookingService;
        private readonly IBus bus;
        private readonly ICache cache;
        private readonly ILogger<CableBrandService> logger;
        private readonly JournalBusService journalService;
        private readonly CableCache brandCache;
        private readonly ITrnManagerServiceClient trnManagerService;

        public CableBrandService(
            IBrandApiService brandApiService,
            IStoreWebService storeWebService,
            IBus bus,
            IBookingService bookingService,
            ICache cache,
            ILogger<CableBrandService> logger,
            ITrnManagerServiceClient trnManagerService)
        {
            this.brandApiService = brandApiService;
            this.storeWebService = storeWebService;
            this.bookingService = bookingService;
            this.bus = bus;
            this.cache = cache;
            this.logger = logger;
            this.journalService = new JournalBusService(this.bus);
            this.brandCache = new CableCache(this.brandApiService, this.cache);
            this.trnManagerService = trnManagerService;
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

        public IApiResponse<OrderResponse> CreateOrder(OperationContext context)
        {
            this.logger.LogInformation($"Kibana id {context.KId}");
            var orders = this.brandApiService.Run<OrderResponseModel, OrderResponse>(this.PrepareRequest(new OrderRequest(context)), context.KId);
            return orders;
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

        /// <summary>
        /// Dummy method for further development
        /// </summary>
        /// <param name="request">An object of <see cref="IApiRequest"/>.</param>
        /// <returns>Modified <see cref="IApiRequest"/>.</returns>
        private IApiRequest PrepareRequest(IApiRequest request) => request;

        public Task<ProcessDTO> GetCustomerAsync(OperationContext context) => throw new NotSupportedException(); // We dont have get customer for cable

        public Task PublishJournalAsync(
            Guid contextId,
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

        private void PublishJournal(
            Guid contextId,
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

        private async Task SaveDocuments(
            OrderDTO target,
            EasyPrincipal principal,
            OrderDocuments documents)
        {
            target.Documents ??= new System.Collections.Generic.List<DocumentDTO>();

            foreach (var file in documents.Cable)
            {
                string fileName = $"{DateTime.Now.ToString(Defaults.UniqueDateTime)}_{file.Filename}";

                await this.bus.Publish<IBlobFileUploadRequest>(new
                {
                    ContainerName = Core.Storage.Azure.Domain.Constants.BlobContainerNames.Contracts,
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

                // add transaction file to Transaction Manager
                //await this.trnManagerService.AddTransactionFile(target.Id.ToString(), new FileModel()
                //{
                //    Id = Guid.NewGuid().ToString(),
                //    Path = file?.Filename,
                //    Name = file?.Filename,
                //    DateTime = DateTime.UtcNow.ToString(),
                //    InitiateId = string.Empty,
                //    ConfirmId = string.Empty,
                //    Type = CableOrderHelper.GetTypeFromFileName(file?.Filename),
                //    Status = ETmStatus.done,
                //});
            }
        }

        private void ValidateProcess(
            ProcessDTO process,
            EasyPrincipal user)
        {
            process.Created = DateTime.Now;
            process.Creator = user.Identity.Name;

            process.Orders?.ForEach(x =>
            {
                x.Created = DateTime.Now;
                x.Creator = user.Identity.Name;
            });
        }

        private void ApplyUnity(ProcessDTO process, OrderBase orderBase, EasyPrincipal principal)
        {
            var j = process.Current.ProductList
                .Join(this.brandCache.Data.ApiPortfolio.Portfolio.Cable, p => p, a => a.productCode, (p, a) => new { P = p, A = a })
                .Where(x => x.A.businessUnitId == Easy.Domain.Common.Constants.Brands.UnityMediaKey)
                .Count();

            if (j > 0)
            {
                if (principal.UnitySalesId.IsNumeric())
                {
                    throw new EasyException(ErrorCodes.Container.Cable.UnitySalesIdMissingOrWrong);
                }

                orderBase.order.Cable.vendorIdentification.SalesId = int.Parse(principal.UnitySalesId);
            }
        }

        public async Task<OrderStateResponseRaw> GetOrderState(OperationContext context)
        {
            var state = this.brandApiService.Run<OrderStateResponse, OrderStateResponseRaw>(this.PrepareRequest(new OrderStateRequest(context)));

            return await Task.FromResult(state.Data);
        }

        public async Task<OrderDTO> InitiateAsync(OperationContext context)
        {
            OrderInitiateDTO model = context.Model as OrderInitiateDTO;

            var process = await this.bookingService.Initiate(model.OrderId);

            OrderDTO result = new OrderDTO()
            {
                Id = process.Current.Id
            };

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
                    throw EasyException.FromApi(res.Error);
                }

                var response = JsonConvert.DeserializeObject<OrderDocumentsBase>(res.Result.Raw);

                await this.SaveDocuments(result, context.Principal, response.OrderDocuments);
            }
            catch (Exception ex)
            {
                this.logger.LogError($"Problem with init Order:{context.Id}{ex.Message}/{ex}");

                await this.PublishJournalAsync(
                    context.Id,
                    context.Principal,
                    ERequestState.failed,
                    EJournalType.Exception,
                    $"error{context.Id}{ex.Message}/{ex}");

                throw ex;
            }

            return result;
        }

        public async Task<BaseWrapperResponse> GetRequest(OperationContext context)
        {
            OrderInitiateDTO model = context.Model as OrderInitiateDTO;

            ContractDTO result = new ContractDTO();

            var process = await this.bookingService.Initiate(model.OrderId);

            return new BaseWrapperResponse()
            {
                Data = this.PrepareOrder(process, context.Principal)
            };
        }

        public AvailabilityBrand AvailabilityGetSync(string addressId)
        {
            var availabilityResponse = CableOrderHelper.AvailabilityGet(this, this.brandCache.Data.ApiPortfolio, addressId);
            return availabilityResponse.Collection.First().Value;
        }

        public async Task<ContractDTO> ConfirmAsync(OperationContext context)
        {
            OrderConfirmDTO model = context.Model as OrderConfirmDTO;

            ContractDTO result = new ContractDTO();

            var process = await this.bookingService.Initiate(model.OrderId);

            try
            {
                var order = this.PrepareOrder(process, context.Principal);

                CableOrderHelper.AppllyContractSummary(order, process);

                var ctx = new OperationContext()
                {
                    ParentId = context.Id,
                    Model = order,
                    Principal = context.Principal,
                    Id = Guid.NewGuid(),
                    KId = Guid.NewGuid()
                };

                IApiResponse<OrderResponse> res = this.CreateOrder(ctx);
                await this.bookingService.AddOrderHistoryAsync(new OrderHistoryDTO
                {
                    OrderId = model.OrderId,
                    Type = EOrderHistoryType.RemoteFinalized,
                    Text = "Cable Order Finalize",
                    KId = ctx.KId,
                });

                if (res.Ok)
                {
                    if (!string.IsNullOrEmpty(res.Data.orders.cable.id))
                    {
                        result = await this.bookingService.AddContractToOrderAsync(process.Current, (c) =>
                        {
                            c.ContractId = res.Data.orders.cable.id;
                        });
                    }
                }
                else
                {
                    throw EasyException.FromApi(res.Error);
                }
            }
            catch (Exception ex)
            {
                this.logger.LogError($"Problem with init Order:{context.Id}{ex.Message}/{ex}");

                await this.PublishJournalAsync(
                    context.Id,
                    context.Principal,
                    ERequestState.failed,
                    EJournalType.Exception,
                    $"error{context.Id}{ex.Message}/{ex}");

                throw ex;
            }

            return result;
        }

        private OrderBase PrepareOrder(ProcessDTO process, EasyPrincipal principal)
        {
            if (string.IsNullOrEmpty(process.Customer.Address.AddressId))
            {
                throw new EasyException(ErrorCodes.Container.Cable.MissingAddressId);
            }

            var orderBase = CableOrderHelper.Prepare(process, principal);

            this.ApplyUnity(process, orderBase, principal);

            var availabilityResponse = CableOrderHelper.SyncAvailability(process, this, this.brandCache.Data.ApiPortfolio);

            CableOrderHelper.PrepareOrderSelectionPortfolio(orderBase, process, availabilityResponse, this.brandCache.Data.ApiPortfolio);

            CableOrderHelper.ApplyDeliveryInfo(orderBase, process);

            CableOrderHelper.ApplyConsents(orderBase, process);

            CableOrderHelper.ApplyVendor(orderBase, principal, CableOrderHelper.HasUnity(process.Current.Selection, availabilityResponse));

            return orderBase;
        }
    }
}
