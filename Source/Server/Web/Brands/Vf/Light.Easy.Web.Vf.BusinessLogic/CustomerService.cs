namespace Light.Easy.Web.Vf.BusinessLogic
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Cache.BusinessLogic;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Store.Web;
    using MassTransit;

    public class CustomerService : BaseService, Easy.Vf.BusinessLogic.Abstractions.ICustomerService
    {
        private readonly IStoreWebService storeWebService;

        public CustomerService(
            IBrandApiService brandApiService,
            IStoreWebService storeWebService,
            IBookingService bookingService,
            ICache cache,
            IBus bus)
            : base(brandApiService, bookingService, cache, bus)
        {
            this.storeWebService = storeWebService;

            //this.dealerCache = new DealerCache(this.brandApiService, this.storeWebService, this.cache);
        }

        public Task<ProcessDTO> LoginAsync(OperationContext context) =>
            this.GetCustomerAsync(context);

        public async Task<ProcessDTO> GetCustomerAsync(OperationContext operation)
        {
            /*ProcessDTO res = new ProcessDTO()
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
                .Run<CustomerResponse, Customer>(
                    this.PrepareRequest(new CustomerRequest(operation), token));

            if (customer.Error == null)
            {
                try
                {
                    MappingProfile.MapperInstance.Map(customer.Data, res.Customer);
                    res.Customer.Password = ((CustomerLogin)operation.Model).Password;
                    res.Customer.Salutation = customer.Data.Gender == EGender.MALE ? ESalutation.male : ESalutation.female;

                    var contract = MappingProfile.MapperInstance
                        .Map(customer.Data.Contract, new ContractDTO());

                    var booked = this.brandApiService
                        .Run<CustomerBookedProductsResponse, BookedProduct>(
                            this.PrepareRequest(new CustomerBookedProductsRequest(operation), token)) ?? throw new EasyException(ErrorCodes.Customer.CustomerBooked);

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
                        .Run<CustomerBookableProductsResponse, BookableProducts>(
                            this.PrepareRequest(new CustomerBookableProductsRequest(operation), token)) ?? throw new EasyException(ErrorCodes.Customer.CustomerBookable);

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

                    if (emailStatus.Ok)
                    {
                        res.Customer.EmailStatus = emailStatus.Data.Statuss.ToString();
                    }

                    // store it to DB
                    await this.bookingService.Auto(res);
                }
                catch (Exception e)
                {
                }
            }
            else
            {
                res.AppendError(EasyException.FromApi(customer.Error));
            }

            await this.PublishJournalAsync(operation, res.Error == null ? ERequestState.done : ERequestState.failed, EJournalType.login, login.Username);

            return res;*/
            return new ProcessDTO();
        }

        public Task<CustomerContractCancellationDTO> GetCustomerContractsAsync(OperationContext operation) => throw new NotImplementedException();
    }
}
