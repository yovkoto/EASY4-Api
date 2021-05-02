namespace Light.Easy.Web.Otelo.BusinessLogic
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Store.Web;
    using Domain.Model;
    using Domain.Request;
    using Domain.Response;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;
    using Newtonsoft.Json;
    using Light.Easy.Web.Otelo.Domain.Model.Consent;
    using System.Globalization;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Web.Otelo.BusinessLogic.Abstractions;
    using Light.Easy.Booking.Domain;
    using MassTransit;
    using Serilog;
    using Light.Easy.Domain.Shared.Context;

    public class CustomerService : BaseService, Abstractions.ICustomerService
    {
        readonly IStoreWebService storeWebService;
        readonly IContractCancellationService contractCancellationService;
        //readonly DealerCache dealerCache;
        private readonly ILogger logger;

        readonly ICustomerRepository customerRepository;

        public CustomerService(
            IContractCancellationService contractCancellationService,
            ICustomerRepository customerRepository,
            IBrandApiService brandApiService,
            IStoreWebService storeWebService,
            IBookingService bookingService,
            ICache cache,
            AuthTokenRepository tokenRepository,
            IBus bus,
            ILogger logger) : base(brandApiService, bookingService, cache, bus)
        {
            this.logger = logger;
            this.contractCancellationService = contractCancellationService;
            //this.brandApiService = brandApiService;
            this.storeWebService = storeWebService;
            this.customerRepository = customerRepository;
            //this.cache = cache;
            //this.bookingService = bookingService;
            //this.tokenRepository = tokenRepository;

            this.dealerCache = new DealerCache(this.brandApiService, this.storeWebService, this.cache);
        }

        public Task<ProcessDTO> LoginAsync(OperationContext operation)
            => this.GetCustomerAsync(operation);

        public async Task<ProcessDTO> GetCustomerAsync(OperationContext operation)
        {
            ProcessDTO res = new ProcessDTO()
            {
                Id = operation.Id,
                Creator = operation.Principal.Identity.Name,
                Created = DateTime.Now,
                BusinessCase = EBusinessCase.login,
                Customer = new CustomerDTO() { }
            };

            var token = await this.tokenRepository.Get(operation, true);

            CustomerLogin login = operation.Model as CustomerLogin;

            await this.dealerCache.Init(operation.Principal);

            // remove previous contract data for the msisdn
            await this.dealerCache.RemoveCustomer(login.Username);

            var customer = this.brandApiService
                .Run<CustomerResponse, Domain.Model.Customer.Customer>(
                    this.PrepareRequest(new CustomerRequest(operation), token));

            if (customer.Error == null)
            {
                try
                {
                    MappingProfile.MapperInstance.Map(customer.Data, res.Customer);
                    res.Customer.Password = ((CustomerLogin)operation.Model).Password;

                    var contract = MappingProfile.MapperInstance
                        .Map(customer.Data.Contract, new ContractDTO());

                    var booked = this.brandApiService
                        .Run<CustomerBookedProductsResponse, Domain.Model.Customer.BookedProduct>(
                            this.PrepareRequest(new CustomerBookedProductsRequest(operation), token));

                    contract.BookedProduct = MappingProfile.MapperInstance
                        .Map(booked.Data.BookedTariff, new ProductDTO());

                    contract.ContractStartDate = DateTime.Parse(booked.Data.BookedTariff.ContractStartDate, CultureInfo.InvariantCulture);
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
                        .Run<CustomerBookableProductsResponse, Domain.Model.Customer.BookableProducts>(
                            this.PrepareRequest(new CustomerBookableProductsRequest(operation), token));

                    contract.BookableProducts =
                        bookable.Data.Tariffs
                            .Select(x => MappingProfile.MapperInstance.Map<ProductDTO>(x))
                            .ToList();

                    contract.BookableOptions =
                        bookable.Data.Options
                            .Select(x => MappingProfile.MapperInstance.Map<OptionDTO>(x))
                            .ToList();

                    var promotions = this.brandApiService
                        .Run<CustomerPromotionsResponse, PromotionList>(
                            this.PrepareRequest(new CustomerPromotionsRequest(operation), token));

                    if (promotions.Ok)
                    {
                        contract = await this.dealerCache
                            .GetPortfolioForCustomer(
                                contract, (List<Promotion>)promotions.Data.GetData());
                    }

                    if (res.Customer.Market == EMarket.PUA)
                    {
                        //load topups
                        contract.Topup = new TopupDTO();

                        var single = this.brandApiService
                            .Run<TopupSingleResponse, TopupSingleDTO>(
                                this.PrepareRequest(new CustomerTopupSingleRequest(operation), token));

                        if (single.Ok)
                        {
                            contract.Topup.Single = single.Data;
                        }

                        var auto = this.brandApiService
                            .Run<TopupAutoResponse, TopupAutoDTO>(
                                this.PrepareRequest(new TopupAutoRequest(operation), token));

                        if (auto.Ok)
                        {
                            contract.Topup.Auto = auto.Data;
                        }
                    }

                    var payment = this.brandApiService
                        .Run<CustomerPaymentResponse, Domain.Model.Customer.Payment>(
                            this.PrepareRequest(new CustomerPaymentRequest(operation), token));

                    if (payment.Ok)
                    {
                        res.Customer.Payment = payment.Data.ToDTO();
                    }

                    var consumption = this.brandApiService
                        .Run<CustomerConsumptionResponse, Domain.Model.Customer.Consumption>(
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
                        .Run<CustomerConsentsGetResponse, Domain.Model.Consent.CustomerConsentsModel>(
                            this.PrepareRequest(new CustomerConsentsRequest(operation, false), token));

                    if (consents.Error == null)
                    {
                        //MappingProfile.MapperInstance.Map(consents.Data, res.Customer.Consents);
                        res.Customer.Consents =
                            MappingProfile.MapperInstance.Map<CustomerConsentsModel, ConsentsDTO>(consents.Data, new ConsentsDTO());
                    }

                    var gdpr = this.brandApiService
                        .Run<CustomerGdprGetResponse, Domain.Model.Consent.Gdpr>(
                            this.PrepareRequest(new CustomerGdprRequest(operation, false), token));

                    var emailStatus = this.brandApiService
                        .Run<CustomerEmailStatusResponse, EmailConfirmation>(
                            this.PrepareRequest(new CustomerEmailStatusRequest(operation), token));

                    if (emailStatus.Ok)
                        res.Customer.EmailStatus = emailStatus.Data.Statuss.ToString();

                    //store it to DB
                    await this.bookingService.Auto(res);

                    // temp disabled !!! dont delete
                    await this.SetDismissalCancellation(operation, token);
                    await this.SetTerminationCancellation(operation, token);

                }
                catch (Exception e)
                {
                    this.logger.Error(e.Message);
                    //throw new EasyException(ErrorCodes.Database.InsertFailed, e);
                }
            }
            else
            {
                res.AppendError(EasyException.FromApi(customer.Error));
            }

            this.PublishJournalAsync(operation, res.Error == null ? ERequestState.done : ERequestState.failed, EJournalType.login, login.Username);

            return res;
        }

        public async Task<object> UpdateConsents(OperationContext operation)
        {
            var token = await this.tokenRepository.Get(operation, true);

            var consentsUpdate = base.brandApiService
                .Run<ConsentsUnpdateResponse, object>(
                    base.PrepareRequest(new ConsentsUpdateRequest(operation, ""), token)
                );
            return consentsUpdate;
        }

        public async Task<bool> SetTerminationCancellation(OperationContext operation, AuthToken token)
        {
            var customerContract = await this.GetCustomerContractsAsync(operation);

            foreach (var contract in customerContract.Contracts)
            {
                var cancellationValue = base.brandApiService
                    .Run<CustomerContractTerminationCancellationResponse, CustomerContractTerminationCancellation>(
                        base.PrepareRequest(new CustomerContractTerminationCancellationRequest(operation, contract.Msisdn), token));

                if (cancellationValue.Data is null || cancellationValue.Data.TerminationReasons is null || cancellationValue.Data.TerminationReasons.Length == 0)
                {
                    return false;
                }

                var contractCancellation = new ContractCancellation
                {
                    RemoteContractId = contract.ContractId,
                    Model = JsonConvert.SerializeObject(cancellationValue.Data),
                    ContractId = contract.Id
                };

                this.contractCancellationService.AddCancellation(contractCancellation);
            }

            return true;
        }

        public async Task<bool> SetDismissalCancellation(OperationContext operation, AuthToken token)
        {
            var customerContract = await this.GetCustomerContractsAsync(operation);

            foreach (var contract in customerContract.Contracts)
            {
                var cancellationValue = this.brandApiService
                    .Run<CustomerContractDismissalCancellationResponse, CustomerContractDismissalCancellation>(
                        base.PrepareRequest(new CustomerContractDismissalCancellationRequest(operation, contract.Msisdn), token));

                if (cancellationValue.Data is null || cancellationValue?.Data?.PossibleDismissal?.PossibleDismissalReasons?.Length == 0)
                {
                    return false;
                }

                var contractCancellation = new ContractCancellation
                {
                    RemoteContractId = contract.ContractId,
                    Model = JsonConvert.SerializeObject(cancellationValue.Data),
                    ContractId = contract.Id
                };

                this.contractCancellationService.AddCancellation(contractCancellation);
            }

            return true;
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

        public ContractDismissalDTO ContractDismiss(OperationContext operation,
            AuthToken token)
        {
            var api = this.brandApiService
                .Run<ContractDismissalResponse, ContractDismissalDTO>(
                    this.PrepareRequest(new ContractDismissalRequest(operation), token));

            return api.Data;
        }

        public ContractTerminateDTO ContractTerminate(OperationContext operation,
            AuthToken token)
        {
            var api = this.brandApiService
                .Run<ContractTerminateResponse, ContractTerminateDTO>(
                    this.PrepareRequest(new ContractTerminateRequest(operation), token));

            return api.Data;
        }

        public Easy.Domain.Data.DTO.PaymentDTO UpdatePayment(OperationContext operation,
            AuthToken token)
        {
            var api = this.brandApiService
                .Run<CustomerUpdatePaymentResponse, Easy.Domain.Data.DTO.PaymentDTO>(
                    this.PrepareRequest(new CustomerUpdatePaymentRequest(operation), token));

            return api.Data;
        }

        public PhoneDTO UpdatePhone(OperationContext operation,
            AuthToken token)
        {
            var api = this.brandApiService
                .Run<CustomerUpdatePhoneResponse, PhoneDTO>(
                    this.PrepareRequest(new CustomerUpdatePhoneRequest(operation), token));

            return api.Data;
        }

        public EmailConfirmation EmailValidation(OperationContext operation,
            AuthToken token)
        {
            operation.Model = new CustomerLogin()
            {
                Username = operation.ClientContext.ClientId
            };

            var api = this.brandApiService
                .Run<CustomerEmailSendResponse, EmailConfirmation>(
                    this.PrepareRequest(new CustomerEmailSendRequest(operation), token));

            return api.Data;
        }

        public ProcessDTO Test(object input)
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
                this.dealerCache.Init(EasyPrincipal.ForDemo()).GetAwaiter().GetResult();

                var c = JsonConvert.DeserializeObject<Domain.Model.Customer.Customer>(data["customer"]);

                MappingProfile.MapperInstance.Map(c, res.Customer);

                res.Customer.Contracts = new List<Light.Easy.Domain.Data.DTO.ContractDTO>() {
                    new ContractDTO() {
                        Actions = new List<CustomerActivityDTO>()
                    }
                };

                MappingProfile.MapperInstance.Map(c.Contract, res.Customer.Contracts[0]);

                var booked = JsonConvert.DeserializeObject<Domain.Model.Customer.BookedProduct>(data["booked"]);

                res.Customer.Contracts[0].BookedProduct = MappingProfile.MapperInstance.Map(booked.BookedTariff, new ProductDTO());
                res.Customer.Contracts[0].BookedProduct.HardwareContracts = booked.HardwareContracts;

                if (booked.BookedTariffoptions != null)
                    res
                        .Customer
                        .Contracts[0]
                        .BookedProduct
                        .Options = booked
                            .BookedTariffoptions
                            .Select(x => MappingProfile.MapperInstance.Map<OptionDTO>(x))
                            .ToList();

                var bookable = JsonConvert.DeserializeObject<Domain.Model.Customer.BookableProducts>(data["bookable"]);

                res
                    .Customer
                    .Contracts[0]
                    .BookableProducts = ((List<Domain.Model.Store.BookableTariff>)bookable.Tariffs)
                        .Select(x => MappingProfile.MapperInstance.Map<ProductDTO>(x))
                        .ToList();

                var prom = (List<Promotion>)JsonConvert.DeserializeObject<PromotionList>(data["promotions"]).GetData();

                this.dealerCache
                    .GetPortfolioForCustomer(res.Customer.Contracts[0], prom);

                var payment = (Domain.Model.Customer.Payment)JsonConvert.DeserializeObject<Domain.Model.Customer.Payment>(data["payment"]);
                if (payment != null)
                    res.Customer.Payment = payment.ToDTO();

                var consumption = JsonConvert.DeserializeObject<Domain.Model.Customer.BookableProducts>(data["consumption"]);

                var documents = JsonConvert.DeserializeObject<Domain.Model.Document.DocumentList>(data["documents"]);
                if (documents.Error == null)
                {
                    res.Customer.Documents = new List<DocumentDTO>();

                    documents.documents.ForEach(x => res.Customer.Documents.Add(MappingProfile.MapperInstance.Map(x, new DocumentDTO())));
                }

                var consents = JsonConvert.DeserializeObject<ConsentsModel>(data["consents"]);
                if (consents.Error == null)
                    MappingProfile.MapperInstance.Map(consents, res.Customer.Consents);

                var gdpr = JsonConvert.DeserializeObject<Domain.Model.Customer.BookableProducts>(data["gdpr"]);

                //store it to DB
                var p = this.bookingService.Auto(res);

                //this.dealerCache.GetBrandCustomer(p.customer.contracts[0], prom);
            }
            catch (Exception e)
            {
                throw new EasyException(ErrorCodes.Database.InsertFailed, e);
            }

            return res;
        }

    }
}
