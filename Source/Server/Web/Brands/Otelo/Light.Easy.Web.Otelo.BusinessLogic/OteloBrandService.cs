namespace Light.Easy.Web.Otelo.BusinessLogic
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Core.Storage.Azure.Domain;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Messaging.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Context;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.Otelo.Domain.Model;
    using Light.Easy.Web.Otelo.Domain.Model.Booking;
    using Light.Easy.Web.Otelo.Domain.Model.Consent;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using Light.Easy.Web.Otelo.Domain.Request;
    using Light.Easy.Web.Otelo.Domain.Response;
    using MassTransit;
    using static Light.Easy.Domain.Common.Constants;
    using System.Linq;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Domain.Common.Enums;

    public class OteloBrandService : BaseService, IBrandContainerService
    {
        readonly IStoreWebService storeWebService;
        // readonly IContractCancellationService cancellationService;
        readonly IPortfolioService portfolioService;

        readonly CustomerService customerService;

        public OteloBrandService(IBrandApiService brandApiService,
            IStoreWebService storeWebService,
            ICache cache,
            IBookingService bookingService,
            IBus bus) : base(brandApiService, bookingService, cache, bus)
        {
            this.storeWebService = storeWebService;

            this.portfolioService = new PortfolioService(this.storeWebService, this.brandApiService);

            this.customerService = new CustomerService(null, null, this.brandApiService, this.storeWebService, this.bookingService, this.cache, this.tokenRepository, this.bus);

            this.dealerCache = new DealerCache(this.brandApiService, this.storeWebService, this.cache);
        }

        public async Task<ProcessDTO> Login(OperationContext context)
        {
            return await this.customerService.LoginAsync(context);
        }

        public async Task<Easy.Domain.Data.DTO.PaymentDTO> UpdatePayment(OperationContext context)
        {
            return await this.customerService.RunWithAuth<Easy.Domain.Data.DTO.PaymentDTO>(context,
                this.customerService.UpdatePayment);
        }

        public async Task<PhoneDTO> UpdatePhone(OperationContext context)
        {
            return await this.customerService.RunWithAuth<PhoneDTO>(context,
                this.customerService.UpdatePhone);
        }

        public async Task<PhoneDTO> ChangeOptions(OperationContext context)
        {
            return await this.customerService.RunWithAuth<PhoneDTO>(context,
                this.customerService.UpdatePhone);
        }

        public async Task<ContractDismissalDTO> CancellationBnt(OperationContext context)
        {
            return await this.customerService.RunWithAuth<ContractDismissalDTO>(context,
                this.customerService.ContractDismiss);
        }

        public async Task<ContractTerminateDTO> CancellationVvlTw(OperationContext context)
        {
            return await this.customerService.RunWithAuth<ContractTerminateDTO>(context,
                this.customerService.ContractTerminate);
        }

        public async Task<EmailConfirmation> EmailValidation(OperationContext context)
        {
            return await this.customerService.RunWithAuth<EmailConfirmation>(context,
                this.customerService.EmailValidation);
        }

        public async Task<BookableProducts> GetBookableProductsAsync(OperationContext context)
        {
            BookableProducts res = new BookableProducts();

            await Task.Run(() =>
            {
                res = ((PortfolioService)this.portfolioService).GetBookableProducts(context);
            });

            return res;
        }

        public async Task<PromotionList> GetPromotionsAsync(OperationContext context)
        {
            //PromotionList res = new PromotionList();

            var res = await Task.Run(() => this.brandApiService.Run<PromotionsResponse, PromotionList>(new PromotionsRequest(context)));

            //await Task.Run(() =>
            //{
            //    res = ((PortfolioService)this.portfolioService).GetPromotions(context);
            //});

            return res.data;
        }

        public async Task<BrandDTO> GetPortfolioAsync(OperationContext context)
        {
            DealerCache pc = new DealerCache(this.brandApiService,
                this.storeWebService,
                this.cache);

            await pc.Init(context.principal);

            return pc.GetBrand();
        }

        public async Task<MnpProviderDTO> GetMnpProviders(OperationContext context)
        {
            var res = await Task.Run(() => this.brandApiService.Run<MnpProvidersResponse, MnpProviders>(new MnpProvidersRequest(context)));

            return res.data.ToDTO();
        }

        public async Task<ProcessDTO> GetCustomerAsync(OperationContext operation)
        {
            return await this.customerService.GetCustomerAsync(operation);
        }

        public async Task<PreactiveCard> ActivationCheck(OperationContext operation)
        {
            var api = this.brandApiService.Run<ActivationCheckResponse, PreactiveCard>(this.PrepareRequest(new ActivationCheckRequest(operation)));

            return api.data;
        }

        public async Task<ProcessDTO> Sync(OperationContext context)
        {
            var model = context.model as ProcessDTO;

            var p = await this.bookingService.Auto(model);

            return p;
        }

        public async Task<ContractDTO> ConfirmAsync(OperationContext context)
        {
            var model = context.model as ProcessConfirmDTO;

            var order = await this.bookingService.GetOrderAsync(model.orderId);

            OrderConfirm confirm = new OrderConfirm() { 
                contractSummaryConfirmed = true,
                msisdn = order.config.msisdn,
                processId = order.contract.remoteProcessId
            };

            var resultConfirm = this.ActivationConfirm(context.Clone(confirm));

            if (resultConfirm.ok)
            {
                var data = resultConfirm.data as OrderConfirmed;

                order.contract.remoteCustomerId = data.customerId;

                order.contract.contractId = data.contractId;

                order.contract = await this.bookingService.ConfirmContractAsync(order.contract);

                this.PublishJournalAsync(context, ERequestState.done, EJournalType.bookingConfirm, $"BNT {order.config.msisdn}");
            }
            else
                throw EasyException.FromApi(resultConfirm.error);

            return order.contract;
        }

        /// <summary>
        /// Thie method will be caled for all api orders - bnt, vvl, tw, berlated and option
        /// </summary>
        /// <param name="operation"></param>
        /// <returns></returns>
        public async Task<OrderDTO> OrderAsync(OperationContext context)
        {
            var process = context.model as ProcessDTO;

            this.ValidateProcess(process, context.principal);

            process = await this.bookingService.Auto(process);

            var model = (context.model as ProcessDTO).orders[0];

            await this.dealerCache.Init(context.principal);

            var currentOrder = process.orders[0]; //await this.bookingService.GetOrderAsync(model.id);

            currentOrder.customer = process.customer;

            var resultInitiate = this.ActivationIntiate(context.Clone(currentOrder));

            if (!resultInitiate.ok)
                throw new EasyException(ErrorCodes.Booking.InitiateFailed, resultInitiate.error);

            context.model = new Domain.Model.Document.Document()
            {
                orderType = EOrderType.preactive, //todo: sm => set correct
                processId = resultInitiate.data.processId,
                login = new CustomerLogin()
                {
                    username = model.config.msisdn
                }
            };

            var resultDocument = this.Document(context);

            if (!resultDocument.ok)
                throw new EasyException(ErrorCodes.Booking.DocumentFailed, resultInitiate.error);

            // append info to document
            resultDocument.data.name = $"{ContainerContext.Current.Configuration.AppKey}-{model.activationType}-{context.principal.Identity.Name}-{DateTime.Now.ToString(Defaults.UniqueDateTime)}.pdf";
            resultDocument.data.type = Easy.Domain.Common.Enums.EDocumentType.contract | Easy.Domain.Common.Enums.EDocumentType.contractsummary;

            /* !!!!! dont deelte !!!!!!!!
            var client = this.bus.CreateRequestClient<IBlobFileUploadRequest>();
            var bytes = Convert.FromBase64String(resultDocument.data.document);

            using var request = client.Create(new
            {
                ContainerName = BlobContainers.Contracts,
                BlobName = resultDocument.data.name,
                ContentType = "application/pdf",
                Data = bytes
            });

            try
            {
                var response = await request.GetResponse<IBlobFileUploadResponse<string>>();
                var savedId = response.Message.Id;
            }
            catch (Exception e)
            {
                throw new EasyException(ErrorCodes.Storage.SaveFailed, e);
            }
            */

            try
            {
                currentOrder = await this.bookingService.AddDocumentToOrderAsync(new AddDocumentToOrder() { orderId = model.id, document = resultDocument.data });

                // for easy3 we have to deliver the document as base64
                var doc = currentOrder.documents.Where(x => x.name == resultDocument.data.name).FirstOrDefault();
                doc.document = resultDocument.data.document;
                currentOrder.documents = new System.Collections.Generic.List<DocumentDTO>()
                {
                    doc
                };
            }
            catch (Exception e)
            {
                //throw new EasyException(ErrorCodes.Booking.DocumentOrder, e);
            }

            await this.bookingService.AddContractToOrder(currentOrder, (c) =>
            {
                c.remoteProcessId = resultInitiate.data.processId;
                c.msisdn = model.config.msisdn;
            });

            currentOrder.products = null;

            this.PublishJournalAsync(context, ERequestState.done, EJournalType.bookingPrint, $"{currentOrder.activationType.ToString()}/{model.config.msisdn}");

            return currentOrder;
        }

        private void ValidateProcess(ProcessDTO process, 
            EasyPrincipal user) {
            process.created = DateTime.Now;
            process.creator = user.Identity.Name;

            process.orders.ForEach(x => {
                x.created = DateTime.Now;
                x.creator = user.Identity.Name;
            });
        }

        public IApiResponse<OrderInitiated> ActivationIntiate(OperationContext operation)
        {
            var data = operation.model as OrderDTO;

            AuthToken token = null;

            if (data.activationType == Easy.Domain.Common.Enums.EActivationType.updateContract
                || data.activationType == Easy.Domain.Common.Enums.EActivationType.belatedPorting
                || data.activationType == Easy.Domain.Common.Enums.EActivationType.bookService)
            {
                var t = this.tokenRepository.Get(operation.Clone(new Light.Easy.Domain.Shared.Models.CustomerLogin() { username = data.config.msisdn }));
                t.Wait();
                token = t.Result;
            }

            var request = new ActivationInitiateRequest(operation, this.dealerCache.epmPortfolio, data.customer);

            return this.brandApiService.Run<ActivationInitiateResponse, OrderInitiated>(this.PrepareRequest(request, token));
        }

        public IApiResponse<OrderConfirmed> ActivationConfirm(OperationContext operation)
        {
            var data = operation.model as OrderConfirm;

            AuthToken token = null;

            if (data.activationType == Easy.Domain.Common.Enums.EActivationType.updateContract
                || data.activationType == Easy.Domain.Common.Enums.EActivationType.bookService)
            {
                var t = this.tokenRepository.Get(operation.Clone(new Light.Easy.Domain.Shared.Models.CustomerLogin() { username = data.msisdn }));
                t.Wait();
                token = t.Result;
            }

            return this.brandApiService.Run<ActivationConfirmResponse, OrderConfirmed>(this.PrepareRequest(new ActivationConfirmRequest(operation), token));
        }

        public IApiResponse<Domain.Model.Document.Document> Document(OperationContext operation)
        {
            var data = operation.model as Domain.Model.Document.Document;

            AuthToken token = null;

            if (data.orderType == EOrderType.updateContract || data.orderType == EOrderType.service)
            {
                var t = this.tokenRepository.Get(operation.Clone(new CustomerLogin() { username = data.login.username }));
                t.Wait();
                token = t.Result;
            }

            return this.brandApiService.Run<DocumentResponse, Domain.Model.Document.Document>(this.PrepareRequest(new DocumentRequest(operation), token));
        }

        public Consents GetConsents(OperationContext operation)
        {
            var api = this.brandApiService.Run<ConsentsResponse, Consents>(this.PrepareRequest(new ConsentsRequest(operation)));

            return api.data;
        }

        public IApiResponse<Domain.Model.Validation.Address> ValidateAddress(OperationContext operation)
        {
            return this.brandApiService.Run<ValidateAddressResponse, Domain.Model.Validation.Address>(this.PrepareRequest(new ValidateAddressRequest(operation)));
        }

        public IApiResponse<Domain.Model.Validation.Payment> ValidatePayment(OperationContext operation)
        {
            return this.brandApiService.Run<ValidatePaymentResponse, Domain.Model.Validation.Payment>(this.PrepareRequest(new ValidatePaymentRequest(operation)));
        }


        private ContractDTO FinalizeConfirm() {
            return null;
        }

        public async Task<object> Test(object someData)
        {
#if !DEBUG
            return Task.CompletedTask;
#else
            //var cnt = await this.bookingService.GetCountProcess();
            var oc = someData as OperationContext;
            this.PublishJournal(oc, ERequestState.done, EJournalType.login, "asdasd");
            return null;
            //var oc = someData as OperationContext;

            //return await this.bookingService.Auto(oc.model as ProcessDTO);
            //this.customerService.Test(someData);
#endif
        }
    }
}
