namespace Light.Easy.Web.Otelo.BusinessLogic
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Messaging.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Common.Context;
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
    using Light.Easy.Domain.Common.Enums;
    using System.Collections.Generic;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Web.Otelo.BusinessLogic.Abstractions;
    using Light.Easy.Web.Otelo.Domain.Model.Legacy;

    public class OteloBrandService : BaseService, IBrandContainerService
    {
        readonly IStoreWebService storeWebService;
        // readonly IContractCancellationService cancellationService;
        readonly IPortfolioService portfolioService;

        readonly Abstractions.ICustomerService customerService;

        readonly ILegacyService legacyService;

        public OteloBrandService(IBrandApiService brandApiService,
            IStoreWebService storeWebService,
            ICache cache,
            IBookingService bookingService,
            IBus bus,
            Abstractions.ICustomerService customerService,
            ILegacyService legacyService
            ) : base(brandApiService, bookingService, cache, bus)
        {
            this.storeWebService = storeWebService;

            this.portfolioService = new PortfolioService(this.storeWebService, this.brandApiService);

            this.legacyService = legacyService;

            this.customerService = customerService;

            this.dealerCache = new DealerCache(this.brandApiService, this.storeWebService, this.cache);
        }

        public async Task<ProcessDTO> Login(OperationContext context)
        {
            return await this.customerService.LoginAsync(context);
        }

        public async Task<Easy.Domain.Data.DTO.PaymentDTO> UpdatePayment(OperationContext context)
        {
            return await this.customerService.RunWithAuthLocal<Easy.Domain.Data.DTO.PaymentDTO>(context,
                this.customerService.UpdatePayment);
        }

        public async Task<PhoneDTO> UpdatePhone(OperationContext context)
        {
            return await this.customerService.RunWithAuthLocal<PhoneDTO>(context,
                this.customerService.UpdatePhone);
        }

        public async Task<PhoneDTO> ChangeOptions(OperationContext context)
        {
            return await this.customerService.RunWithAuthLocal<PhoneDTO>(context,
                this.customerService.UpdatePhone);
        }

        public async Task<ContractDismissalDTO> CancellationBnt(OperationContext context)
        {
            return await this.customerService.RunWithAuthLocal<ContractDismissalDTO>(context,
                this.customerService.ContractDismiss);
        }

        public async Task<ContractTerminateDTO> CancellationVvlTw(OperationContext context)
        {
            return await this.customerService.RunWithAuthLocal<ContractTerminateDTO>(context,
                this.customerService.ContractTerminate);
        }

        public async Task<EmailConfirmation> EmailValidation(OperationContext context)
        {
            return await this.customerService.RunWithAuthDirect<EmailConfirmation>(context,
                this.customerService.EmailValidation);
        }

        public async Task<EmptyDTO> UpdateConsents(OperationContext context)
        {
            return await this.customerService.RunWithAuthDirect<EmptyDTO>(context,
                this.customerService.UpdateConsents);
        }

        public async Task<EmptyDTO> CreateTopupSingle(OperationContext context)
        {
            return await this.customerService.RunWithAuthDirect<EmptyDTO>(context,
                this.customerService.CreateTopupSingle);
        }

        public async Task<EmptyDTO> UpdateTopupAuto(OperationContext context)
        {
            return await this.customerService.RunWithAuthDirect<EmptyDTO>(context,
                this.customerService.UpdateTopupAuto);
        }

        public async Task<EmptyDTO> DeleteTopupAuto(OperationContext context)
        {
            return await this.customerService.RunWithAuthDirect<EmptyDTO>(context,
                this.customerService.DeleteTopupAuto);
        }

        public async Task<ImeiRegister> ImeiRegister(OperationContext context)
        {
            ImeiRegister res = new ImeiRegister();

            await Task.Run(() =>
            {
                res = this.legacyService.ImeiRegister(context);
            });

            return res;
        }

        public async Task<TerminateContract> TerminateContract(OperationContext context)
        {
            return await this.legacyService.RunWithAuthDirect<TerminateContract>(context,
               this.legacyService.TerminateContract);
        }

        public async Task<RevokeRenewContract> RevokeRenewContract(OperationContext context)
        {
            return await this.legacyService.RunWithAuthDirect<RevokeRenewContract>(context,
               this.legacyService.RevokeRenewContract);
        }

        public async Task<CancelChangeTariff> CancelChangeTariff(OperationContext context)
        {
            return await this.legacyService.RunWithAuthDirect<CancelChangeTariff>(context,
                this.legacyService.CancelChangeTariff);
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

        public async Task<BookableProducts> GetBookableProductsAsyncTest(OperationContext context)
        {
            var res = new BookableProducts();

           // await this.dealerCache.Init(context.Principal);

            //var r = this.dealerCache.GetBrandTest();

            await Task.Run(() =>
            {
                res = ((PortfolioService)this.portfolioService).GetBookableProducts(context);
            });

            return res;
        }

        public async Task<BrandDTO> TransferTarriffstoProduct(OperationContext context, List<BookableProducts> products)
        {
            await this.dealerCache.Init(context.Principal);

            var r = this.dealerCache.GetBrandTest(products);

            return r;
        }


        public async Task<PromotionList> GetPromotionsAsync(OperationContext context)
        {
            //PromotionList res = new PromotionList();

            var res = await Task.Run(() => this.brandApiService.Run<PromotionsResponse, PromotionList>(new PromotionsRequest(context)));

            //await Task.Run(() =>
            //{
            //    res = ((PortfolioService)this.portfolioService).GetPromotions(context);
            //});

            return res.Data;
        }

        public async Task<BrandDTO> GetPortfolioAsync(OperationContext context)
        {
            DealerCache pc = new DealerCache(this.brandApiService,
                this.storeWebService,
                this.cache);

            await pc.Init(context.Principal);

            return pc.GetBrand();
        }

        public async Task<MnpProviderDTO> GetMnpProvidersAsync(OperationContext context)
        {
            var res = await Task.Run(() => this.brandApiService.Run<MnpProvidersResponse, MnpProviders>(new MnpProvidersRequest(context)));

            return res.Data.ToDTO();
        }

        public async Task<ProcessDTO> GetCustomerAsync(OperationContext operation)
        {
            return await this.customerService.GetCustomerAsync(operation);
        }

        public async Task<PreactiveCard> ActivationCheck(OperationContext operation)
        {
            var api = await Task.Run(() => this.brandApiService.Run<ActivationCheckResponse, PreactiveCard>(this.PrepareRequest(new ActivationCheckRequest(operation))));

            return api.Data;
        }

        public async Task<PreactiveCard> ImeiRegistration(OperationContext operation)
        {
            var api = await Task.Run(() => this.brandApiService.Run<ActivationCheckResponse, PreactiveCard>(this.PrepareRequest(new ImeiRegisterRequest(operation))));

            return api.Data;
        }

        public async Task<ProcessDTO> Sync(OperationContext context)
        {
            var model = context.Model as ProcessDTO;

            var p = await this.bookingService.Auto(model);

            return p;
        }

        public async Task<ContractDTO> ConfirmAsync(OperationContext context)
        {
            var model = context.Model as ProcessConfirmDTO;

            var order = await this.bookingService.GetOrderAsync(model.orderId);

            OrderConfirm confirm = new OrderConfirm()
            {
                ContractSummaryConfirmed = false,
                Msisdn = order.Config.Msisdn,
                ProcessId = order.Contract.RemoteProcessId,
                ActivationType = order.ActivationType
            };

            var resultConfirm = this.ActivationConfirm(context.Clone(confirm));

            if (resultConfirm.Ok)
            {
                var data = resultConfirm.Data as OrderConfirmed;

                // if removeService or addService there is no data
                if (data != null)
                {
                    order.Contract.RemoteCustomerId = data.CustomerId;

                    order.Contract.ContractId = data.ContractId;
                }

                order.Contract = await this.bookingService.ConfirmContractAsync(order.Contract);

                await this.PublishJournalAsync(context, ERequestState.done, EJournalType.bookingConfirm, $"BNT {order.Config.Msisdn}");
            }
            else
                throw EasyException.FromApi(resultConfirm.Error);

            return order.Contract;
        }

        /// <summary>
        /// Thie method will be caled for all api orders - bnt, vvl, tw, berlated and option
        /// </summary>
        /// <param name="operation"></param>
        /// <returns></returns>
        public async Task<OrderDTO> InitiateAsync(OperationContext context)
        {
            var process = context.Model as ProcessDTO;

            this.ValidateProcess(process, context.Principal);

            process = await this.bookingService.Auto(process);

            var model = (context.Model as ProcessDTO).Orders[0];

            await this.dealerCache.Init(context.Principal);

            var currentOrder = process.Orders[0]; //await this.bookingService.GetOrderAsync(model.id);

            currentOrder.Customer = process.Customer;

            var resultInitiate = this.ActivationIntiate(context.Clone(currentOrder));

            if (!resultInitiate.Ok)
                throw new EasyException(ErrorCodes.Booking.InitiateFailed, resultInitiate.Error);

            context.Model = new Domain.Model.Document.Document(currentOrder)
            {
                processId = resultInitiate.Data.ProcessId,
                login = new CustomerLogin()
                {
                    Username = model.Config.Msisdn
                }
            };

            var resultDocument = this.Document(context);

            if (!resultDocument.Ok)
                throw new EasyException(ErrorCodes.Booking.DocumentFailed, resultInitiate.Error);

            // append info to document
            resultDocument.Data.Name = $"{ContainerContext.Current.Configuration.AppKey}-{model.ActivationType}-{context.Principal.Identity.Name}-{DateTime.Now.ToString(Defaults.UniqueDateTime)}.pdf";
            resultDocument.Data.Type = Easy.Domain.Common.Enums.EDocumentType.contract | Easy.Domain.Common.Enums.EDocumentType.contractsummary;

            /* !!!!! dont deelte !!!!!!!! */
            var client = this.bus.CreateRequestClient<IBlobFileUploadRequest>();
            var bytes = Convert.FromBase64String(resultDocument.Data.Content);

            using var request = client.Create(new
            {
                ContainerName = BlobContainers.Contracts,
                BlobName = resultDocument.Data.Name,
                ContentType = "application/pdf",
                Data = bytes
            });
            /*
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
                currentOrder = await this.bookingService.AddDocumentToOrderAsync(new AddDocumentToOrder() { orderId = model.Id, 
                    document = resultDocument.Data,
                    username = context.Principal.Username});

                // for easy3 we have to deliver the document as base64
                var doc = currentOrder.Documents.Where(x => x.Name == resultDocument.Data.Name).FirstOrDefault();
                doc.content = resultDocument.Data.Content;
                currentOrder.Documents = new System.Collections.Generic.List<DocumentDTO>()
                {
                    doc
                };
            }
            catch(Exception e)
            {
                throw new EasyException(ErrorCodes.Booking.DocumentOrder, e);
            }

            await this.bookingService.AddContractToOrderAsync(currentOrder, (c) =>
            {
                c.RemoteProcessId = resultInitiate.Data.ProcessId;
                c.Msisdn = model.Config.Msisdn;
            });

            currentOrder.Products = null;

            await this.PublishJournalAsync(context, ERequestState.done, EJournalType.bookingPrint, $"{currentOrder.ActivationType.ToString()}/{model.Config.Msisdn}");

            return currentOrder;
        }

        private void ValidateProcess(ProcessDTO process,
            EasyPrincipal user)
        {
            process.Created = DateTime.Now;
            process.Creator = user.Identity.Name;

            if(process.Orders != null)
                process.Orders.ForEach(x =>
                {
                    x.Created = DateTime.Now;
                    x.Creator = user.Identity.Name;
                });
        }

        public IApiResponse<OrderInitiated> ActivationIntiate(OperationContext operation)
        {
            var data = operation.Model as OrderDTO;

            AuthToken token = null;

            if (data.ActivationType == Easy.Domain.Common.Enums.EActivationType.updateContract
                || data.ActivationType == Easy.Domain.Common.Enums.EActivationType.belatedPorting
                || data.ActivationType == Easy.Domain.Common.Enums.EActivationType.bookService
                || data.ActivationType == Easy.Domain.Common.Enums.EActivationType.removeService)
            {
                var t = this.tokenRepository.Get(operation.Clone(new Light.Easy.Domain.Shared.Models.CustomerLogin() { Username = data.Config.Msisdn }));
                t.Wait();
                token = t.Result;
            }

            var request = new ActivationInitiateRequest(operation, this.dealerCache.epmPortfolio, data.Customer);

            return this.brandApiService.Run<ActivationInitiateResponse, OrderInitiated>(this.PrepareRequest(request, token));
        }

        public IApiResponse<OrderConfirmed> ActivationConfirm(OperationContext operation)
        {
            var data = operation.Model as OrderConfirm;

            AuthToken token = null;

            if (data.ActivationType == Easy.Domain.Common.Enums.EActivationType.updateContract
                || data.ActivationType == Easy.Domain.Common.Enums.EActivationType.bookService
                || data.ActivationType == Easy.Domain.Common.Enums.EActivationType.removeService
                || data.ActivationType == Easy.Domain.Common.Enums.EActivationType.belatedPorting)
            {
                var t = this.tokenRepository.Get(operation.Clone(new Light.Easy.Domain.Shared.Models.CustomerLogin() { Username = data.Msisdn }));
                t.Wait();
                token = t.Result;
            }

            return this.brandApiService.Run<ActivationConfirmResponse, OrderConfirmed>(this.PrepareRequest(new ActivationConfirmRequest(operation), token));
        }

        public IApiResponse<Domain.Model.Document.Document> Document(OperationContext operation)
        {
            var data = operation.Model as Domain.Model.Document.Document;

            AuthToken token = null;

            if (data.orderType == EOrderType.updateContract || data.orderType == EOrderType.serviceCancel || data.orderType == EOrderType.service || data.orderType == EOrderType.belatedMnp)
            {
                var t = this.tokenRepository.Get(operation.Clone(new CustomerLogin() { Username = data.login.Username }));
                t.Wait();
                token = t.Result;
            }

            return this.brandApiService.Run<DocumentResponse, Domain.Model.Document.Document>(this.PrepareRequest(new DocumentRequest(operation), token));
        }

        public ConsentsModel GetConsents(OperationContext operation)
        {
            var api = this.brandApiService.Run<ConsentsResponse, ConsentsModel>(this.PrepareRequest(new ConsentsRequest(operation)));

            return api.Data;
        }

        public async Task<Domain.Model.Validation.Address> ValidateAddressAsync(OperationContext operation)
        {
            var res = await this.brandApiService.RunAsync<ValidateAddressResponse, Domain.Model.Validation.Address>(this.PrepareRequest(new ValidateAddressRequest(operation)));

            return res.Data;
        }

        public async Task<Domain.Model.Validation.Payment> ValidatePaymentAsync(OperationContext operation)
        {
            var res = await this.brandApiService.RunAsync<ValidatePaymentResponse, Domain.Model.Validation.Payment>(this.PrepareRequest(new ValidatePaymentRequest(operation)));

            return res.Data;
        }

        private ContractDTO FinalizeConfirm()
        {
            return null;
        }

        public async Task<object> Test(object someData)
        {

            //var cnt = await this.bookingService.GetCountProcess();
            var oc = someData as OperationContext;
            await Task.Run(() => this.PublishJournal(oc, ERequestState.done, EJournalType.login, "asdasd"));
            return null;
            //var oc = someData as OperationContext;

            //return await this.bookingService.Auto(oc.model as ProcessDTO);
            //this.customerService.Test(someData);
        }
    }
}
