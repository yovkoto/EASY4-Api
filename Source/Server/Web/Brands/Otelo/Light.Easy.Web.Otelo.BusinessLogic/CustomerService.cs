namespace Light.Easy.Web.Otelo.BusinessLogic
{
    using Easy.Domain.Common.Models;
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.Otelo.BusinessLogic.Abstractions;
    using Light.Easy.Web.Otelo.Domain.Model;
    using Light.Easy.Web.Otelo.Domain.Model.Consent;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using Light.Easy.Web.Otelo.Domain.Request;
    using Light.Easy.Web.Otelo.Domain.Response;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;
    using ILogger = Serilog.ILogger;
    using Light.Easy.Cache.BusinessLogic;
    using Light.Easy.Fraud.Domain.Mongo;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Domain.Common.Interfaces;

    public class CustomerService : BaseService, Abstractions.ICustomerService
    {
        private readonly IStoreWebService storeWebService;
        private readonly IContractCancellationService contractCancellationService;
        private readonly ILogger<CustomerService> logger;
        private readonly ICustomerRepository customerRepository;
        private readonly IMongoService mongo;

        public CustomerService(
            IContractCancellationService contractCancellationService,
            ICustomerRepository customerRepository,
            IBrandApiService brandApiService,
            IStoreWebService storeWebService,
            IBookingService bookingService,
            ICache cache,
            IBus bus,
            ILogger<CustomerService> logger)
            : base(brandApiService, bookingService, cache, bus)
        {
            this.logger = logger;
            this.contractCancellationService = contractCancellationService;
            this.storeWebService = storeWebService;
            this.customerRepository = customerRepository;

            this.dealerCache = new DealerCache(this.brandApiService, this.storeWebService, this.cache);
        }

        public async Task<IApiResponse<Mtan>> CreateTanAsync(OperationContext context)
        {
            var token = AuthTokenRepository.GetMagmaBasicAuth();

            var mtan = await this.brandApiService
                .RunAsync<SendMtanResponse, Mtan>(this.PrepareRequest(new SendMtanRequest(context), token, true));

            return mtan;
        }

        public async Task<ProcessDTO> ContinueWithTanAsync(OperationContext context)
        {
            var token = await this.tokenRepository.Get(context, true);

            if (token != null && token.IsVaIid)
            {
                return await this.GetCustomerAsync(context);
            }

            throw new EasyException(ErrorCodes.Container.Otelo.TanValidationFailed);
        }

        public async Task<ProcessDTO> ContinueSkipAsync(OperationContext context)
        {
            var token = await this.tokenRepository.Get(context, true);

            if (token != null && token.IsVaIid)
            {
                return await this.GetCustomerAsync(context);
            }

            throw new EasyException(ErrorCodes.Container.Otelo.CustomerWithSkipFailed);
        }

        public Task<ProcessDTO> LoginAsync(OperationContext operation)
            => this.GetCustomerAsync(operation);

        public async Task<ContainsError> SkipLoginAsync(OperationContext operation)
        {
            ProcessDTO res = new ProcessDTO()
            {
                Id = operation.Id,
                Creator = operation.Principal.Identity.Name,
                Created = DateTime.Now,
                BusinessCase = EBusinessCase.login,
                Customer = new CustomerDTO()
            };

            CustomerLogin login = operation.Model as CustomerLogin;

            // generate token with skip. Force reset.
            var token = await this.tokenRepository.Get(operation, true);

            if (token != null)
            {
                // get customer in processDTO - token is already there.
                var process = await this.GetCustomerAsync(operation);

                // and cache it.
                if (process.Error == null)
                {
                    await new CustomerCacheService(this.cache, BrandKeys.Otelo, operation.Principal.Username, login.Username).SetAsync(process);
                }
                else
                {
                    throw process.Error;
                }

                this.logger.LogInformation($"Successfully skip-login {login.Username}: {token.Token.AccessToken}");
            }

            return new ContainsError() { };
        }

        public async Task<ProcessDTO> GetCustomerAsync(OperationContext operation)
        {
            ProcessDTO res = new ProcessDTO()
            {
                Id = operation.Id,
                Creator = operation.Principal.Identity.Name,
                Created = DateTime.Now,
                BusinessCase = EBusinessCase.login,
                Customer = new CustomerDTO()
            };

            bool forceNewToken = false;

            CustomerLogin login = operation.Model as CustomerLogin;

            this.logger.LogInformation($"Trying to log user {login.Username}");

            var token = await this.tokenRepository.Get(operation, login.Type == ECustomerLoginType.password);

            this.logger.LogInformation($"Successfully created token with access token: {token.Token.AccessToken} and is it forced token {forceNewToken}");

            await this.dealerCache.Init(operation.Principal);

            // remove previous contract data for the msisdn
            await this.dealerCache.RemoveCustomer(login.Username);

            var customer = this.brandApiService
                .Run<CustomerResponse, Customer>(
                    this.PrepareRequest(new CustomerRequest(operation), token));

            if (customer.Error == null)
            {
                try
                {
                    MappingProfile.MapperInstance.Map(customer.Data, res.Customer);
                    res.Customer.Password = ((CustomerLogin)operation.Model).Password;
                    res.Customer.Salutation =
                        customer.Data.Gender == EGender.MALE ? ESalutation.male : ESalutation.female;

                    var contract = MappingProfile.MapperInstance
                        .Map(customer.Data.Contract, new ContractDTO());

                    var booked = this.brandApiService
                                     .Run<CustomerBookedProductsResponse, BookedProduct>(
                                         this.PrepareRequest(
                                             new CustomerBookedProductsRequest(operation),
                                             token)) ??
                                 throw new EasyException(ErrorCodes.Customer.CustomerBooked);

                    contract.BookedProduct = MappingProfile.MapperInstance
                        .Map(booked.Data.BookedTariff, new ProductDTO());

                    contract.ContractStartDate = DateTime.Parse(
                        booked.Data.BookedTariff.ContractStartDate,
                        CultureInfo.InvariantCulture);
                    contract.ContractPeriod = booked.Data.BookedTariff.ContractPeriod.ToString() + "m";
                    contract.BookedProduct.HardwareContracts = booked.Data.HardwareContracts;

                    if (booked.Data.BookedTariffoptions != null)
                    {
                        contract.BookedProduct.Options =
                            booked
                                .Data
                                .BookedTariffoptions
                                .Select(x => MappingProfile.MapperInstance
                                    .Map<OptionDTO>(x))
                                .ToList();
                    }

                    var bookable = this.brandApiService
                                       .Run<CustomerBookableProductsResponse, BookableProducts>(
                                           this.PrepareRequest(new CustomerBookableProductsRequest(operation),
                                               token)) ??
                                   throw new EasyException(ErrorCodes.Customer.CustomerBookable);

                    contract.BookableProducts =
                        bookable.Data.Tariffs
                            .Select(x => MappingProfile.MapperInstance.Map<ProductDTO>(x))
                            .ToList();

                    contract.BookableOptions =
                        bookable.Data.Options
                            .Select(x => MappingProfile.MapperInstance.Map<OptionDTO>(x))
                            .ToList();

                    var promotions = this.brandApiService
                        .Run<CustomerPromotionsResponse, List>(
                            this.PrepareRequest(new CustomerPromotionsRequest(operation), token));

                    // not ok so reset and continue
                    if (!promotions.Ok)
                    {
                        promotions.Data = new List();
                    }

                    contract = await this.dealerCache
                        .GetPortfolioForCustomer(
                            contract, (List<Promotion>)promotions.Data.GetDataWithoutVaucher());

                    if (res.Customer.Market == EMarket.PUA)
                    {
                        contract.Topup = this.GetCustomerTopup(operation, token);
                    }

                    var payment = this.brandApiService
                        .Run<CustomerPaymentResponse, Payment>(
                            this.PrepareRequest(new CustomerPaymentRequest(operation), token));

                    if (payment.Ok)
                    {
                        res.Customer.Payment = payment.Data.ToDTO();
                    }

                    var consumption = this.brandApiService
                        .Run<CustomerConsumptionResponse, Consumption>(
                            this.PrepareRequest(new CustomerConsumptionRequest(operation), token));

                    if (consumption.Error == null)
                    {
                        contract.Consumption =
                            MappingProfile.MapperInstance
                                .Map<ConsumptionDTO>(consumption.Data);
                    }

                    res.Customer.Contracts.Add(contract);

                    var documents = this.brandApiService
                        .Run<CustomerDocumentsResponse, Domain.Model.Document.DocumentList>(
                            this.PrepareRequest(new CustomerDocumentsGetRequest(operation), token));

                    if (documents.Error == null)
                    {
                        documents
                            .Data
                            .documents
                            .ForEach(x => res
                                .Customer
                                .Documents
                                .Add(MappingProfile.MapperInstance.Map(x, new DocumentDTO())));
                    }

                    var consents = this.brandApiService
                        .Run<CustomerConsentsGetResponse, CustomerConsentsModel>(
                            this.PrepareRequest(new CustomerConsentsRequest(operation, false), token));

                    if (consents.Error == null)
                    {
                        res.Customer.Consents =
                            MappingProfile.MapperInstance.Map(consents.Data, new ConsentsDTO());
                    }

                    var gdpr = this.brandApiService
                        .Run<CustomerGdprGetResponse, Gdpr>(
                            this.PrepareRequest(new CustomerGdprRequest(operation, false), token));

                    var emailStatus = this.brandApiService
                        .Run<CustomerEmailStatusResponse, EmailConfirmation>(
                            this.PrepareRequest(new CustomerEmailStatusRequest(operation), token));

                    var cancelationInfo = this.brandApiService
                        .Run<CustomerContractDismissalCancellationResponse, CustomerContractDismissalCancellation>(
                            this.PrepareRequest(new CustomerContractDismissalCancellationRequest(operation, login.Username), token));

                    if (cancelationInfo.Error == null)
                    {
                        contract.CustomerContractDismissalCancellation =
                            MappingProfile.MapperInstance.Map<CustomerContractDismissalCancellationDTO>(cancelationInfo.Data);
                    }

                    if (emailStatus.Ok)
                    {
                        res.Customer.EmailStatus = emailStatus.Data.Statuss.ToString();
                    }

                    res.Customer.SendMtanOtelo = false;

                    // store it to DB
                    await this.bookingService.Auto(res);
                }
                catch (Exception e)
                {
                    this.logger.LogError(e.Message);
                }
            }
            else
            {
                res.AppendError(EasyException.FromApi(customer.Error));
            }

            await this.PublishJournalAsync(operation, res.Error == null ? ERequestState.done : ERequestState.failed, EJournalType.Login, login.Username);

            return res;
        }

        private TopupDTO GetCustomerTopup(
            OperationContext operation,
            AuthToken token)
        {
            var data = new TopupDTO();

            var single = this.brandApiService
                .Run<TopupSingleResponse, TopupSingleDTO>(
                    this.PrepareRequest(new CustomerTopupSingleRequest(operation), token));

            if (single.Ok)
            {
                data.Single = single.Data;
            }

            var auto = this.brandApiService
                .Run<TopupAutoResponse, TopupAutoDTO>(
                    this.PrepareRequest(new TopupAutoRequest(operation), token));

            data.Auto = new TopupAutoDTO();
            if (auto.Ok)
            {
                data.Auto = auto.Data;
            }

            return data;
        }

        public async Task<CustomerContractCancellationDTO> GetCustomerContractsAsync(OperationContext operation)
        {
            var customer = await this.customerRepository.GetByProccesId(operation.Id);

            if (customer is null)
            {
                return default;
            }

            var contracts = new CustomerContractCancellationDTO
            {
                RemoteCustomerId = customer.CustomerId,
                CustomerId = customer.Id,
                Contracts = customer.Contracts.Select(x => MappingExtensions.To(x, new ContractDTO())).ToList()
            };

            return contracts;
        }

        public async Task<CustomerContractDismissalCancellation> GetContractDismiss(
            OperationContext operation,
            AuthToken token)
        {
            return await this.contractCancellationService.GetContractDismissal(operation, token);
        }

        public async Task<CustomerContractTerminationCancellation> GetContractTerminate(
            OperationContext operation,
            AuthToken token)
        {
            return await this.contractCancellationService.GetContractTermination(operation, token);
        }

        public ContractDismissalDTO ContractDismiss(
            OperationContext operation,
            AuthToken token)
        {
            return this.contractCancellationService.DismissContract(operation, token);
        }

        public ContractTerminateDTO ContractTerminate(
            OperationContext operation,
            AuthToken token)
        {
            return this.contractCancellationService.TerminateContract(operation, token);
        }

        public Easy.Domain.Data.DTO.PaymentDTO UpdatePayment(
            OperationContext operation,
            AuthToken token)
        {
            var api = this.brandApiService
                .Run<CustomerUpdatePaymentResponse, Easy.Domain.Data.DTO.PaymentDTO>(
                    this.PrepareRequest(new CustomerUpdatePaymentRequest(operation), token));

            return api.Data;
        }

        public EmptyDTO UpdateConsents(OperationContext operation, AuthToken token)
        {
            var consentsUpdate = this.brandApiService
                .Run<ConsentsUnpdateResponse, EmptyDTO>(this.PrepareRequest(new ConsentsUpdateRequest(operation, operation.ClientContext.ClientId), token));
            return consentsUpdate.Data;
        }

        public EmptyDTO CreateTopupSingle(OperationContext operation, AuthToken token)
        {
            var topUpUpdate = this.brandApiService
                .Run<TopupSingleCreateResponse, EmptyDTO>(
                    this.PrepareRequest(new TopupSingleCreateRequest(operation), token));

            return topUpUpdate.Data;
        }

        public EmptyDTO UpdateTopupAuto(OperationContext operation, AuthToken token)
        {
            var topUpUpdate = this.brandApiService
                .Run<TopupAutoUpdateResponse, EmptyDTO>(
                    this.PrepareRequest(new TopupAutoUpdateRequest(operation), token));

            return topUpUpdate.Data;
        }

        public EmptyDTO DeleteTopupAuto(OperationContext operation, AuthToken token)
        {
            var topUpUpdate = this.brandApiService
                .Run<TopupAutoDeleteResponse, EmptyDTO>(
                    this.PrepareRequest(new TopupAutoDeleteRequest(operation), token));

            return topUpUpdate.Data;
        }

        public PhoneDTO UpdatePhone(
            OperationContext operation,
            AuthToken token)
        {
            var api = this.brandApiService
                .Run<CustomerUpdatePhoneResponse, PhoneDTO>(
                    this.PrepareRequest(new CustomerUpdatePhoneRequest(operation), token));

            return api.Data;
        }

        public EmailConfirmation EmailValidation(
            OperationContext operation,
            AuthToken token)
        {
            operation.Model = new CustomerLogin()
            {
                Username = operation.ClientContext.ClientId,
            };

            var api = this.brandApiService
                .Run<CustomerEmailSendResponse, EmailConfirmation>(
                    this.PrepareRequest(new CustomerEmailSendRequest(operation), token));

            return api.Data;
        }

        public UpdateEmail UpdateEmail(
            OperationContext operation,
            AuthToken token)
        {
            var api = this.brandApiService
                .Run<CustomerUpdateEmailResponse, UpdateEmail>(
                    this.PrepareRequest(new UpdateEmailRequest(operation), token));

            return api.Data;
        }

        public async Task<ProcessDTO> Test(object input)
        {
            ProcessDTO res = new ProcessDTO()
            {
                Creator = "000",
                Created = DateTime.Now,
                Customer = new CustomerDTO() { },
            };

            Dictionary<string, string> data = input as Dictionary<string, string>;

            try
            {
                this.dealerCache.Init(EasyPrincipal.GetSystem()).GetAwaiter().GetResult();

                var c = JsonConvert.DeserializeObject<Customer>(data["customer"]);

                MappingProfile.MapperInstance.Map(c, res.Customer);

                res.Customer.Contracts = new List<ContractDTO>()
                {
                    new ContractDTO()
                    {
                        Actions = new List<CustomerActivityDTO>()
                    }
                };

                MappingProfile.MapperInstance.Map(c.Contract, res.Customer.Contracts[0]);

                var booked = JsonConvert.DeserializeObject<BookedProduct>(data["booked"]);

                res.Customer.Contracts[0].BookedProduct = MappingProfile.MapperInstance.Map(booked.BookedTariff, new ProductDTO());
                res.Customer.Contracts[0].BookedProduct.HardwareContracts = booked.HardwareContracts;

                if (booked.BookedTariffoptions != null)
                {
                    res
                        .Customer
                        .Contracts[0]
                        .BookedProduct
                        .Options = booked
                            .BookedTariffoptions
                            .Select(x => MappingProfile.MapperInstance.Map<OptionDTO>(x))
                            .ToList();
                }

                var bookable = JsonConvert.DeserializeObject<BookableProducts>(data["bookable"]);

                res
                    .Customer
                    .Contracts[0]
                    .BookableProducts = bookable.Tariffs
                        .Select(x => MappingProfile.MapperInstance.Map<ProductDTO>(x))
                        .ToList();

                var prom = (List<Promotion>)JsonConvert.DeserializeObject<List>(data["promotions"]).GetData();

                this.dealerCache
                    .GetPortfolioForCustomer(res.Customer.Contracts[0], prom).GetAwaiter().GetResult();

                var payment = JsonConvert.DeserializeObject<Payment>(data["payment"]);
                if (payment != null)
                {
                    res.Customer.Payment = payment.ToDTO();
                }

                var consumption = JsonConvert.DeserializeObject<BookableProducts>(data["consumption"]);

                var documents = JsonConvert.DeserializeObject<Domain.Model.Document.DocumentList>(data["documents"]);
                if (documents.Error == null)
                {
                    res.Customer.Documents = new List<DocumentDTO>();

                    documents.documents.ForEach(x => res.Customer.Documents.Add(MappingProfile.MapperInstance.Map(x, new DocumentDTO())));
                }

                var consents = JsonConvert.DeserializeObject<ConsentsModel>(data["consents"]);
                if (consents.Error == null)
                {
                    MappingProfile.MapperInstance.Map(consents, res.Customer.Consents);
                }

                var gdpr = JsonConvert.DeserializeObject<BookableProducts>(data["gdpr"]);

                // store it to DB
                var p = this.bookingService.Auto(res);

                // this.dealerCache.GetBrandCustomer(p.customer.contracts[0], prom);
            }
            catch (Exception e)
            {
                throw new EasyException(ErrorCodes.Database.InsertFailed, e);
            }

            return res;
        }
    }
}
