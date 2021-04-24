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

    public class CustomerService : BaseService, Light.Easy.Web.Otelo.BusinessLogic.Abstractions.ICustomerService
    {
        readonly IStoreWebService storeWebService;
        readonly IContractCancellationService contractCancellationService;
        readonly DealerCache dealerCache;

        readonly ICustomerRepository customerRepository;

        public CustomerService(
            IContractCancellationService contractCancellationService,
            ICustomerRepository customerRepository,
            IBrandApiService brandApiService,
            IStoreWebService storeWebService,
            IBookingService bookingService,
            ICache cache,
            AuthTokenRepository tokenRepository,
            IBus bus) : base(brandApiService, bookingService, cache, bus)
        {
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
                id = operation.id,
                creator = operation.principal.Identity.Name,
                created = DateTime.Now,
                customer = new CustomerDTO() { }
            };

            var token = await this.tokenRepository.Get(operation, true);

            CustomerLogin login = operation.model as CustomerLogin;

            // remove previous contract data for the msisdn
            await this.dealerCache.RemoveCustomer(login.username);

            var customer = this.brandApiService
                .Run<CustomerResponse, Domain.Model.Customer.Customer>(
                    this.PrepareRequest(new CustomerRequest(operation), token));

            if (customer.error == null)
            {
                try
                {
                    MappingProfile.MapperInstance.Map(customer.data, res.customer);
                    res.customer.password = ((CustomerLogin)operation.model).password;

                    var contract = MappingProfile.MapperInstance
                        .Map(customer.data.contract, new ContractDTO());

                    var booked = this.brandApiService
                        .Run<CustomerBookedProductsResponse, Domain.Model.Customer.BookedProduct>(
                            this.PrepareRequest(new CustomerBookedProductsRequest(operation), token));

                    contract.bookedProduct = MappingProfile.MapperInstance
                        .Map(booked.data.bookedTariff, new ProductDTO());

                    contract.contractStartDate = DateTime.Parse(booked.data.bookedTariff.contractStartDate, CultureInfo.InvariantCulture);
                    contract.contractPeriod = booked.data.bookedTariff.contractPeriod.ToString() + "m";
                    contract.bookedProduct.hardwareContracts = booked.data.hardwareContracts;

                    if (booked.data.bookedTariffoptions != null)
                    {
                        contract.bookedProduct.options =
                            booked
                                .data
                                .bookedTariffoptions
                                .Select(x => MappingProfile.MapperInstance
                                    .Map<OptionDTO>(x))
                                .ToList();
                    }

                    var bookable = this.brandApiService
                        .Run<CustomerBookableProductsResponse, Domain.Model.Customer.BookableProducts>(
                            this.PrepareRequest(new CustomerBookableProductsRequest(operation), token));

                    contract.bookableProducts =
                        bookable.data.tariffs
                            .Select(x => MappingProfile.MapperInstance.Map<ProductDTO>(x))
                            .ToList();

                    contract.bookableOptions =
                        bookable.data.options
                            .Select(x => MappingProfile.MapperInstance.Map<OptionDTO>(x))
                            .ToList();

                    var promotions = this.brandApiService
                        .Run<CustomerPromotionsResponse, PromotionList>(
                            this.PrepareRequest(new CustomerPromotionsRequest(operation), token));

                    if (promotions.ok)
                    {
                        await this.dealerCache.Init(operation.principal);

                        contract = await this.dealerCache
                            .GetPortfolioForCustomer(
                                contract, (List<Promotion>)promotions.data.GetData());
                    }

                    if (res.customer.market == EMarket.PUA)
                    {
                        //load topups
                        contract.topup = new TopupDTO();

                        var single = this.brandApiService
                            .Run<TopupSingleResponse, TopupSingleDTO>(
                                this.PrepareRequest(new TopupSingleRequest(operation), token));

                        if (single.ok)
                        {
                            contract.topup.single = single.data;
                        }

                        var auto = this.brandApiService
                            .Run<TopupAutoResponse, TopupAutoDTO>(
                                this.PrepareRequest(new TopupAutoRequest(operation), token));

                        if (auto.ok)
                        {
                            contract.topup.auto = auto.data;
                        }
                    }

                    var payment = this.brandApiService
                        .Run<CustomerPaymentResponse, Domain.Model.Customer.Payment>(
                            this.PrepareRequest(new CustomerPaymentRequest(operation), token));

                    if (payment.ok)
                    {
                        res.customer.payment = payment.data.ToDTO();
                    }

                    var consumption = this.brandApiService
                        .Run<CustomerConsumptionResponse, Domain.Model.Customer.Consumption>(
                            this.PrepareRequest(new CustomerConsumptionRequest(operation), token));

                    if (consumption.error == null)
                    {
                        contract.consumption =
                            MappingProfile.MapperInstance
                                .Map<ConsumptionDTO>(consumption.data);
                    }

                    res.customer.contracts.Add(contract);

                    var documents = this.brandApiService
                        .Run<CustomerDocumentsResponse, Domain.Model.Document.DocumentList>(
                            this.PrepareRequest(new CustomerDocumentsGetRequest(operation), token));

                    if (documents.error == null)
                    {
                        documents
                            .data
                            .documents
                            .ForEach(x => res
                                .customer
                                .documents
                                .Add(MappingProfile.MapperInstance.Map(x, new DocumentDTO())));
                    }

                    var consents = this.brandApiService
                        .Run<CustomerConsentsGetResponse, Domain.Model.Consent.Consents>(
                            this.PrepareRequest(new CustomerConsentsRequest(operation, false), token));

                    if (consents.error == null)
                    {
                        MappingProfile.MapperInstance.Map(consents.data, res.customer.consents);
                    }

                    var gdpr = this.brandApiService
                        .Run<CustomerGdprGetResponse, Domain.Model.Consent.Gdpr>(
                            this.PrepareRequest(new CustomerGdprRequest(operation, false), token));

                    var emailStatus = this.brandApiService
                        .Run<CustomerEmailStatusResponse, EmailConfirmation>(
                            this.PrepareRequest(new CustomerEmailStatusRequest(operation), token));

                    if (emailStatus.ok)
                        res.customer.emailStatus = emailStatus.data.status.ToString();

                    //store it to DB
                    await this.bookingService.Auto(res);

                    await this.SetDismissalCancellation(operation, token);
                    await this.SetTerminationCancellation(operation, token);

                }
                catch (Exception e)
                {
                    //throw new EasyException(ErrorCodes.Database.InsertFailed, e);
                }
            }
            else
            {
                res.AppendError(EasyException.FromApi(customer.error));
            }

            this.PublishJournalAsync(operation, res.error == null ? ERequestState.done : ERequestState.failed, EJournalType.login, login.username);

            return res;
        }

        public async Task<bool> SetTerminationCancellation(OperationContext operation, AuthToken token)
        {
            var customerContract = await this.GetCustomerContractsAsync(operation);

            foreach (var contract in customerContract.contracts)
            {
                var cancellationValue = base.brandApiService
                    .Run<CustomerContractTerminationCancellationResponse, CustomerContractTerminationCancellation>(
                        base.PrepareRequest(new CustomerContractTerminationCancellationRequest(operation, contract.msisdn), token));

                if (cancellationValue.data is null || cancellationValue.data.terminationReasons.Length == 0)
                {
                    return false;
                }

                var contractCancellation = new ContractCancellation
                {
                    remoteContractId = contract.contractId,
                    model = JsonConvert.SerializeObject(cancellationValue.data),
                    contractId = contract.id
                };

                this.contractCancellationService.AddCancellation(contractCancellation);
            }

            return true;
        }

        public async Task<bool> SetDismissalCancellation(OperationContext operation, AuthToken token)
        {
            var customerContract = await this.GetCustomerContractsAsync(operation);

            foreach (var contract in customerContract.contracts)
            {
                var cancellationValue = this.brandApiService
                    .Run<CustomerContractDismissalCancellationResponse, CustomerContractDismissalCancellation>(
                        base.PrepareRequest(new CustomerContractDismissalCancellationRequest(operation, contract.msisdn), token));

                if (cancellationValue.data is null || cancellationValue?.data?.possibleDismissal?.possibleDismissalReasons?.Length == 0)
                {
                    return false;
                }

                var contractCancellation = new ContractCancellation
                {
                    remoteContractId = contract.contractId,
                    model = JsonConvert.SerializeObject(cancellationValue.data),
                    contractId = contract.id
                };

                this.contractCancellationService.AddCancellation(contractCancellation);
            }

            return true;
        }

        public async Task<CustomerContractCancellationDTO> GetCustomerContractsAsync(OperationContext operation)
        {
            var customer = await this.customerRepository.GetByProccesId(operation.id);

            if (customer is null)
            {
                return default;
            }

            var contracts = new CustomerContractCancellationDTO
            {
                remoteCustomerId = customer.customerId,
                customerId = customer.id,
                contracts = customer.contracts.Select(x => MappingExtensions.To(x, new ContractDTO())).ToList()
            };

            return contracts;
        }

        public ContractDismissalDTO ContractDismiss(OperationContext operation,
            AuthToken token)
        {
            var api = this.brandApiService
                .Run<ContractDismissalResponse, ContractDismissalDTO>(
                    this.PrepareRequest(new ContractDismissalRequest(operation), token));

            return api.data;
        }

        public ContractTerminateDTO ContractTerminate(OperationContext operation,
            AuthToken token)
        {
            var api = this.brandApiService
                .Run<ContractTerminateResponse, ContractTerminateDTO>(
                    this.PrepareRequest(new ContractTerminateRequest(operation), token));

            return api.data;
        }

        public Easy.Domain.Data.DTO.PaymentDTO UpdatePayment(OperationContext operation,
            AuthToken token)
        {
            var api = this.brandApiService
                .Run<CustomerUpdatePaymentResponse, Easy.Domain.Data.DTO.PaymentDTO>(
                    this.PrepareRequest(new CustomerUpdatePaymentRequest(operation), token));

            return api.data;
        }

        public PhoneDTO UpdatePhone(OperationContext operation,
            AuthToken token)
        {
            var api = this.brandApiService
                .Run<CustomerUpdatePhoneResponse, PhoneDTO>(
                    this.PrepareRequest(new CustomerUpdatePhoneRequest(operation), token));

            return api.data;
        }

        public EmailConfirmation EmailValidation(OperationContext operation,
            AuthToken token)
        {
            operation.model = new CustomerLogin()
            {
                username = operation.clientContext.clientId
            };

            var api = this.brandApiService
                .Run<CustomerEmailSendResponse, EmailConfirmation>(
                    this.PrepareRequest(new CustomerEmailSendRequest(operation), token));

            return api.data;
        }

        public ProcessDTO Test(object input)
        {
            ProcessDTO res = new ProcessDTO()
            {
                creator = "000",
                created = DateTime.Now,
                customer = new CustomerDTO() { },
            };

            Dictionary<string, string> data = input as Dictionary<string, string>;

            try
            {
                this.dealerCache.Init(EasyPrincipal.ForDemo()).GetAwaiter().GetResult();

                var c = JsonConvert.DeserializeObject<Domain.Model.Customer.Customer>(data["customer"]);

                MappingProfile.MapperInstance.Map(c, res.customer);

                res.customer.contracts = new List<Light.Easy.Domain.Data.DTO.ContractDTO>() {
                    new ContractDTO() {
                        actions = new List<CustomerActivityDTO>()
                    }
                };

                MappingProfile.MapperInstance.Map(c.contract, res.customer.contracts[0]);

                var booked = JsonConvert.DeserializeObject<Domain.Model.Customer.BookedProduct>(data["booked"]);

                res.customer.contracts[0].bookedProduct = MappingProfile.MapperInstance.Map(booked.bookedTariff, new ProductDTO());
                res.customer.contracts[0].bookedProduct.hardwareContracts = booked.hardwareContracts;

                if (booked.bookedTariffoptions != null)
                    res
                        .customer
                        .contracts[0]
                        .bookedProduct
                        .options = booked
                            .bookedTariffoptions
                            .Select(x => MappingProfile.MapperInstance.Map<OptionDTO>(x))
                            .ToList();

                var bookable = JsonConvert.DeserializeObject<Domain.Model.Customer.BookableProducts>(data["bookable"]);

                res
                    .customer
                    .contracts[0]
                    .bookableProducts = ((List<Domain.Model.Store.BookableTariff>)bookable.tariffs)
                        .Select(x => MappingProfile.MapperInstance.Map<ProductDTO>(x))
                        .ToList();

                var prom = (List<Promotion>)JsonConvert.DeserializeObject<PromotionList>(data["promotions"]).GetData();

                this.dealerCache
                    .GetPortfolioForCustomer(res.customer.contracts[0], prom);

                var payment = (Domain.Model.Customer.Payment)JsonConvert.DeserializeObject<Domain.Model.Customer.Payment>(data["payment"]);
                if (payment != null)
                    res.customer.payment = payment.ToDTO();

                var consumption = JsonConvert.DeserializeObject<Domain.Model.Customer.BookableProducts>(data["consumption"]);

                var documents = JsonConvert.DeserializeObject<Domain.Model.Document.DocumentList>(data["documents"]);
                if (documents.error == null)
                {
                    res.customer.documents = new List<DocumentDTO>();

                    documents.documents.ForEach(x => res.customer.documents.Add(MappingProfile.MapperInstance.Map(x, new DocumentDTO())));
                }

                var consents = JsonConvert.DeserializeObject<Consents>(data["consents"]);
                if (consents.error == null)
                    MappingProfile.MapperInstance.Map(consents, res.customer.consents);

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
