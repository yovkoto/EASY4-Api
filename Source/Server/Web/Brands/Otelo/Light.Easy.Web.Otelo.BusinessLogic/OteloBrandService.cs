namespace Light.Easy.Web.Otelo.BusinessLogic
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Messaging.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.Otelo.BusinessLogic.Abstractions;
    using Light.Easy.Web.Otelo.Domain.Model;
    using Light.Easy.Web.Otelo.Domain.Model.Booking;
    using Light.Easy.Web.Otelo.Domain.Model.Consent;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using Light.Easy.Web.Otelo.Domain.Model.Legacy;
    using Light.Easy.Web.Otelo.Domain.Model.Mnp;
    using Light.Easy.Web.Otelo.Domain.Request;
    using Light.Easy.Web.Otelo.Domain.Response;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Light.Easy.Web.Support.Domain.Models;
    using static Light.Easy.Domain.Common.Constants;
    using System.Collections.Generic;
    using Light.Easy.Booking.DataAccess;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.Support.Abstractions;

    public class OteloBrandService : BaseService, IBrandContainerService
    {
        private readonly IStoreWebService storeWebService;

        // readonly IContractCancellationService cancellationService;
        private readonly IPortfolioService portfolioService;

        private readonly Abstractions.ICustomerService customerService;

        private readonly ILegacyService legacyService;

        private readonly ITmBaseService trnManagerService;

        private readonly ILogger<OteloBrandService> logger;

        public OteloBrandService(
            IBrandApiService brandApiService,
            IStoreWebService storeWebService,
            ICache cache,
            IBookingService bookingService,
            IBus bus,
            Abstractions.ICustomerService customerService,
            ILegacyService legacyService,
            ITmBaseService trnManagerService,
        ILogger<OteloBrandService> logger)
            : base(brandApiService, bookingService, cache, bus)
        {
            this.storeWebService = storeWebService;
            this.portfolioService = new PortfolioService(this.storeWebService, this.brandApiService);
            this.legacyService = legacyService;
            this.customerService = customerService;
            this.trnManagerService = trnManagerService;
            this.dealerCache = new DealerCache(this.brandApiService, this.storeWebService, this.cache);
            this.logger = logger;
        }

        public async Task<IApiResponse<Mtan>> CreateTanAsync(OperationContext context) => await this.customerService.CreateTanAsync(context);

        public async Task<ProcessDTO> ContinueWithTanAsync(OperationContext context) => await this.customerService.ContinueWithTanAsync(context);

        public async Task<ProcessDTO> ContinueSkipAsync(OperationContext context) => await this.customerService.ContinueSkipAsync(context);

        public async Task<ContainsError> SkipLoginAsync(OperationContext context) => await this.customerService.SkipLoginAsync(context);

        public async Task<ProcessDTO> Login(OperationContext context)
        {
            return await this.customerService.LoginAsync(context);
        }

        public async Task<PaymentDTO> UpdatePayment(OperationContext context)
        {
            return await this.customerService.RunWithAuthLocal(
                context,
                this.customerService.UpdatePayment);
        }

        public async Task<PhoneDTO> UpdatePhone(OperationContext context)
        {
            return await this.customerService.RunWithAuthLocal<PhoneDTO>(
                context,
                this.customerService.UpdatePhone);
        }

        public async Task<PhoneDTO> ChangeOptions(OperationContext context)
        {
            return await this.customerService.RunWithAuthLocal<PhoneDTO>(
                context,
                this.customerService.UpdatePhone);
        }

        public async Task<ContractDismissalDTO> CancellationBnt(OperationContext context)
        {
            return await this.customerService.RunWithAuthLocal<ContractDismissalDTO>(
                context,
                this.customerService.ContractDismiss);
        }

        public async Task<ContractTerminateDTO> CancellationVvlTw(OperationContext context)
        {
            return await this.customerService.RunWithAuthLocal<ContractTerminateDTO>(
                context,
                this.customerService.ContractTerminate);
        }

        public async Task<EmailConfirmation> EmailValidation(OperationContext context)
        {
            return await this.customerService.RunWithAuthDirect<EmailConfirmation>(
                context,
                this.customerService.EmailValidation);
        }

        public async Task<UpdateEmail> UpdateEmail(OperationContext context)
        {
            return await this.customerService.RunWithAuthDirect<UpdateEmail>(
                context,
                this.customerService.UpdateEmail);
        }

        public async Task<EmptyDTO> UpdateConsents(OperationContext context)
        {
            return await this.customerService.RunWithAuthDirect<EmptyDTO>(
                context,
                this.customerService.UpdateConsents);
        }

        public async Task<EmptyDTO> CreateTopupSingle(OperationContext context)
        {
            return await this.customerService.RunWithAuthDirect<EmptyDTO>(
                context,
                this.customerService.CreateTopupSingle);
        }

        public async Task<EmptyDTO> UpdateTopupAuto(OperationContext context)
        {
            return await this.customerService.RunWithAuthDirect<EmptyDTO>(
                context,
                this.customerService.UpdateTopupAuto);
        }

        public async Task<EmptyDTO> DeleteTopupAuto(OperationContext context)
        {
            return await this.customerService.RunWithAuthDirect<EmptyDTO>(
                context,
                this.customerService.DeleteTopupAuto);
        }

        public async Task<ImeiRegisterResult> ImeiRegister(OperationContext context)
        {
            ImeiRegister res = new ImeiRegister();

            await Task.Run(() =>
            {
                res = this.legacyService.ImeiRegister(context);
            });

            if (res.Error != null)
            {
                throw EasyException.FromApi((ApiError)res.Error.ApiError);
            }
            else
            {
                return new ImeiRegisterResult { Data = res };
            }
        }

        public async Task<TerminateContractGet> TerminateContractGet(OperationContext context)
        {
            return await this.legacyService.RunWithAuthDirect<TerminateContractGet>(
                context,
                this.legacyService.TerminateContractGet);
        }

        public async Task<RevokeRenewContract> RevokeRenewContract(OperationContext context)
        {
            return await this.legacyService.RunWithAuthDirect<RevokeRenewContract>(
                context,
                this.legacyService.RevokeRenewContract);
        }

        public async Task<CancelChangeTariff> CancelChangeTariff(OperationContext context)
        {
            return await this.legacyService.RunWithAuthDirect<CancelChangeTariff>(
                context,
                this.legacyService.CancelChangeTariff);
        }

        public async Task<TerminateContractPut> TerminateContractPut(OperationContext context)
        {
            TerminateContractPut res = new TerminateContractPut();

            await Task.Run(() =>
            {
                res = this.legacyService.TerminateContractPut(context);
            });

            return res;
        }

        public async Task<RevokeRenewContract> RevokeRenewContractPut(OperationContext context)
        {
            RevokeRenewContract res = new RevokeRenewContract();

            await Task.Run(() =>
            {
                res = this.legacyService.RevokeRenewContractPut(context);
            });

            return res;
        }

        public async Task<CancelChangeTariff> CancelChangeTariffPut(OperationContext context)
        {
            CancelChangeTariff res = new CancelChangeTariff();

            await Task.Run(() =>
            {
                res = this.legacyService.CancelChangeTariffPut(context);
            });

            return res;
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

        public async Task<List> GetPromotionsAsync(OperationContext context)
        {
            IApiResponse<List> res = await Task.Run(() => this.brandApiService.Run<PromotionsResponse, List>(new PromotionsRequest(context)));

            return res.Data;
        }

        public async Task<BrandDTO> GetPortfolioAsync(OperationContext context)
        {
            DealerCache pc = new DealerCache(
                this.brandApiService,
                this.storeWebService,
                this.cache);

            await pc.Init(context.Principal);

            return pc.GetBrand();
        }

        public async Task<MnpProviderDTO> GetMnpProvidersAsync(OperationContext context)
        {
            IApiResponse<MnpProviders> res = await Task.Run(() => this.brandApiService.Run<MnpProvidersResponse, MnpProviders>(new MnpProvidersRequest(context)));

            return res.Data.ToDTO();
        }

        public async Task<ProcessDTO> GetCustomerAsync(OperationContext operation)
        {
            return await this.customerService.GetCustomerAsync(operation);
        }

        public async Task<PreactiveCard> ActivationCheck(OperationContext operation)
        {
            IApiResponse<PreactiveCard> api = await Task.Run(() => this.brandApiService.Run<ActivationCheckResponse, PreactiveCard>(this.PrepareRequest(new ActivationCheckRequest(operation))));

            return api.Data;
        }

        public async Task<PreactiveCard> ImeiRegistration(OperationContext operation)
        {
            IApiResponse<PreactiveCard> api = await Task.Run(() => this.brandApiService.Run<ActivationCheckResponse, PreactiveCard>(this.PrepareRequest(new ImeiRegisterRequest(operation))));

            return api.Data;
        }

        public async Task<ProcessDTO> Sync(OperationContext context)
        {
            ProcessDTO model = context.Model as ProcessDTO;

            ProcessDTO p = await this.bookingService.Auto(model);

            return p;
        }

        public async Task<ContractDTO> ConfirmAsync(OperationContext context)
        {
            OrderConfirmDTO model = context.Model as OrderConfirmDTO;

            OrderDTO order = await this.bookingService.GetOrderAsync(model.OrderId);

            OrderConfirm confirm = new OrderConfirm()
            {
                ContractSummaryConfirmed = model.ContractSummaryConfirmed,
                Msisdn = order.Config.First().Msisdn,
                ProcessId = order.Contract.RemoteProcessId,
                ActivationType = order.ActivationType
            };

            context.KId = Guid.NewGuid();

            IApiResponse<OrderConfirmed> resultConfirm = this.ActivationConfirm(context.Clone(confirm));
            await this.bookingService.AddOrderHistoryAsync(new OrderHistoryDTO
            {
                OrderId = model.OrderId,
                Type = EOrderHistoryType.RemoteFinalized,
                Text = "Otelo Order Finalize",
                KId = context.KId,
            });

            if (resultConfirm.Ok)
            {
                OrderConfirmed data = resultConfirm.Data;

                // if removeService or addService there is no data
                if (data != null)
                {
                    // v.g. 21.12.2021 -> https://lightds.atlassian.net/browse/EO-707
                    if (order.ActivationType == EActivationType.belatedPorting)
                    {
                        order.Contract.ContractId = data.PortingContractId;
                    }
                    else
                    {
                        order.Contract.RemoteCustomerId = data.CustomerId;

                        order.Contract.ContractId = data.ContractId;
                    }
                }

                order.Contract = await this.bookingService.ConfirmContractAsync(order.Contract);

                // update order in Transaction Manager
                // await this.trnManagerService.UpdateExistingTransaction(order.Contract.RemoteProcessId, order);

                await this.PublishJournalAsync(context, ERequestState.done, EJournalType.BookingConfirm, $"BNT {order.Config.First().Msisdn}");
            }
            else
            {
                throw EasyException.FromApi(resultConfirm.Error);
            }

            return order.Contract;
        }

        /// <summary>
        /// Thie method will be caled for all api orders - bnt, vvl, tw, berlated and option.
        /// </summary>
        /// <param name="operation"></param>
        /// <returns></returns>
        public async Task<OrderDTO> InitiateAsync(OperationContext context)
        {
            var temp = context.Model as OrderInitiateDTO;

            var process = await this.bookingService.Initiate(temp.OrderId);

            await this.dealerCache.Init(context.Principal);

            OrderDTO currentOrder = process.Current;

            currentOrder.Customer = process.Customer;

            IApiResponse<OrderInitiated> resultInitiate = this.ActivationIntiate(context.Clone(currentOrder));

            if (!resultInitiate.Ok)
            {
                throw new EasyException(ErrorCodes.Booking.InitiateFailed, resultInitiate.Error);
            }

            context.Model = new Domain.Model.Document.Document(currentOrder)
            {
                processId = resultInitiate.Data.ProcessId,
                login = new CustomerLogin()
                {
                    Username = process.Current.Config.First().Msisdn
                }
            };

            IApiResponse<Domain.Model.Document.Document> resultDocument = this.Document(context);

            if (!resultDocument.Ok)
            {
                throw new EasyException(ErrorCodes.Booking.DocumentFailed, resultInitiate.Error);
            }

            // append info to document
            resultDocument.Data.Name = $"{ContainerContext.Current.Configuration.AppKey}-{process.Current.ActivationType}-{context.Principal.Identity.Name}-{DateTime.Now.ToString(Defaults.UniqueDateTime)}.pdf";
            resultDocument.Data.Type = EDocumentType.contract | EDocumentType.contractsummary;

            /* !!!!! dont deelte !!!!!!!! */
            IRequestClient<IBlobFileUploadRequest> client = this.bus.CreateRequestClient<IBlobFileUploadRequest>();
            byte[] bytes = Convert.FromBase64String(resultDocument.Data.Content);

            using RequestHandle<IBlobFileUploadRequest> request = client.Create(new
            {
                ContainerName = Core.Storage.Azure.Domain.Constants.BlobContainerNames.Contracts,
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
                    orderId = process.Current.Id,
                    document = resultDocument.Data,
                    username = context.Principal.Username
                });

                // add transaction file to Transaction Manager
                await this.trnManagerService.AddTransactionFile(process.Current.Id.ToString(), new FileModel()
                {
                    Id = resultDocument?.Data?.Id,
                    Path = resultDocument?.Data?.Name,
                    Name = resultDocument?.Data?.Name,
                    DateTime = resultDocument?.Data?.Date,
                    InitiateId = string.Empty,
                    ConfirmId = string.Empty,
                    Type = (ETmFileType?)resultDocument?.Data?.Type,
                    Status = (ETmStatus?)process?.Current?.Documents?.Where(d => d.Id == resultDocument.Data.Id).FirstOrDefault().State,
                });

                // for easy3 we have to deliver the document as base64
                DocumentDTO doc = currentOrder.Documents.Where(x => x.Name == resultDocument.Data.Name).FirstOrDefault();
                if (doc != null)
                {
                    doc.Content = resultDocument.Data.Content;
                    currentOrder.Documents = new System.Collections.Generic.List<DocumentDTO>()
                    {
                        doc
                    };
                }
            }
            catch (Exception e)
            {
                throw new EasyException(ErrorCodes.Booking.DocumentOrder, e);
            }

            await this.bookingService.AddContractToOrderAsync(currentOrder, (c) =>
            {
                c.RemoteProcessId = resultInitiate.Data.ProcessId;
                c.Msisdn = process.Current.Config.First().Msisdn;
            });

            currentOrder.Products = null;

            await this.PublishJournalAsync(context, ERequestState.done, EJournalType.BookingPrint, $"{currentOrder.ActivationType}/{process.Current.Config.First().Msisdn}");

            return currentOrder;
        }

        private void ValidateProcess(
            ProcessDTO process,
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

        public IApiResponse<OrderInitiated> ActivationIntiate(OperationContext operation)
        {
            OrderDTO data = operation.Model as OrderDTO;

            AuthToken token = null;

            if (data.ActivationType == EActivationType.updateContract
                || data.ActivationType == EActivationType.belatedPorting
                || data.ActivationType == EActivationType.bookService
                || data.ActivationType == EActivationType.removeService)
            {
                Task<AuthToken> t = this.tokenRepository.Get(operation.Clone(new Light.Easy.Domain.Shared.Models.CustomerLogin() { Username = data.Config.First().Msisdn }));
                t.Wait();
                token = t.Result;
            }

            ActivationInitiateRequest request = new ActivationInitiateRequest(operation, this.dealerCache.EpmPortfolio, data.Customer);

            return this.brandApiService.Run<ActivationInitiateResponse, OrderInitiated>(this.PrepareRequest(request, token));
        }

        public IApiResponse<OrderConfirmed> ActivationConfirm(OperationContext operation)
        {
            OrderConfirm data = operation.Model as OrderConfirm;

            AuthToken token = null;

            if (data.ActivationType == EActivationType.updateContract
                || data.ActivationType == EActivationType.bookService
                || data.ActivationType == EActivationType.removeService
                || data.ActivationType == EActivationType.belatedPorting)
            {
                Task<AuthToken> t = this.tokenRepository.Get(operation.Clone(new CustomerLogin() { Username = data.Msisdn }));
                t.Wait();
                token = t.Result;
            }

            this.logger.LogInformation($"Kibana id {operation.KId}");

            return this.brandApiService.Run<ActivationConfirmResponse, OrderConfirmed>(this.PrepareRequest(new ActivationConfirmRequest(operation), token), operation.KId);
        }

        public IApiResponse<Domain.Model.Document.Document> Document(OperationContext operation)
        {
            Domain.Model.Document.Document data = operation.Model as Domain.Model.Document.Document;

            AuthToken token = null;

            if (data.orderType == EOrderType.updateContract || data.orderType == EOrderType.serviceCancel || data.orderType == EOrderType.service || data.orderType == EOrderType.belatedMnp)
            {
                Task<AuthToken> t = this.tokenRepository.Get(operation.Clone(new CustomerLogin() { Username = data.login.Username }));
                t.Wait();
                token = t.Result;
            }

            return this.brandApiService.Run<DocumentResponse, Domain.Model.Document.Document>(this.PrepareRequest(new DocumentRequest(operation), token));
        }

        public ConsentsModel GetConsents(OperationContext operation)
        {
            IApiResponse<ConsentsModel> api = this.brandApiService.Run<ConsentsResponse, ConsentsModel>(this.PrepareRequest(new ConsentsRequest(operation)));

            return api.Data;
        }

        public async Task<Domain.Model.Validation.Address> ValidateAddressAsync(OperationContext operation)
        {
            IApiResponse<Domain.Model.Validation.Address> res = await this.brandApiService.RunAsync<Domain.Request.ValidateAddressResponse, Domain.Model.Validation.Address>(this.PrepareRequest(new Domain.Request.ValidateAddressRequest(operation)));

            return res.Data;
        }

        public async Task<Domain.Model.Validation.Payment> ValidatePaymentAsync(OperationContext operation)
        {
            IApiResponse<Domain.Model.Validation.Payment> res = await this.brandApiService.RunAsync<ValidatePaymentResponse, Domain.Model.Validation.Payment>(this.PrepareRequest(new ValidatePaymentRequest(operation)));

            return res.Data;
        }

        public async Task<MnpStatusSummary> CheckMnpStatus(OperationContext operation, string msisdn)
        {
            IApiResponse<MnpInfo> res = await this.brandApiService
                .RunAsync<MnpStatusCheckResponse, MnpInfo>(this.PrepareRequest(new MnpStatusCheckRequest(operation, msisdn)));

            if (res.Error != null)
            {
                throw EasyException.FromApi(res.Error);
            }

            return MnpStatusSummary.FromInfo(res.Data);
        }

        public async Task<Domain.Model.Document.Document> PrintBEW(OperationContext operation, string msisdn)
        {
            AuthToken token = null;

            Task<AuthToken> t = this.tokenRepository.Get(operation.Clone(new Light.Easy.Domain.Shared.Models.CustomerLogin() { Username = msisdn }));
            t.Wait();
            token = t.Result;

            IApiResponse<Domain.Model.Document.Document> res = await this.brandApiService
                .RunAsync<DocumentResponse, Domain.Model.Document.Document>(this.PrepareRequest(new BEWprintRequest(operation, msisdn), token));

            if (res.Error != null)
            {
                throw EasyException.FromApi(res.Error);
            }
            else
            {
                Domain.Model.Document.Document resultDocument = res.Data;
                resultDocument.Name = $"{ContainerContext.Current.Configuration.AppKey}-BEW_Selfcare-{operation.Principal.Identity.Name}-{DateTime.Now.ToString(Defaults.UniqueDateTime)}.pdf";
                resultDocument.Type = EDocumentType.bew;

                IRequestClient<IBlobFileUploadRequest> client = this.bus.CreateRequestClient<IBlobFileUploadRequest>();
                byte[] bytes = Convert.FromBase64String(resultDocument.Content);

                using RequestHandle<IBlobFileUploadRequest> request = client.Create(new
                {
                    ContainerName = Core.Storage.Azure.Domain.Constants.BlobContainerNames.Contracts,
                    BlobName = resultDocument.Name,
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

            return res.Data;
        }

        public async Task<object> Test(object someData)
        {
            // var cnt = await this.bookingService.GetCountProcess();
            OperationContext oc = someData as OperationContext;
            await Task.Run(() => this.PublishJournal(oc, ERequestState.done, EJournalType.Login, "asdasd"));
            return null;

            // var oc = someData as OperationContext;

            // return await this.bookingService.Auto(oc.model as ProcessDTO);
            // this.customerService.Test(someData);
        }
    }
}
