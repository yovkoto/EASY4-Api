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
    using Light.Easy.Web.Otelo.Domain.Model;
    using Light.Easy.Web.Otelo.Domain.Request;
    using Light.Easy.Web.Otelo.Domain.Response;
    using Serilog;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;
    using Newtonsoft.Json;
    using Light.Easy.Web.Otelo.Domain.Model.Consent;
    using Light.Easy.Web.Otelo.Domain;
    using Light.Easy.Domain.Common;
    using System.Globalization;
    using Light.Easy.Domain.Shared.Models;

    internal class CustomerService : BaseService, ICustomerService
    {
        readonly IBrandApiService brandApiService;
        readonly IStoreWebService storeWebService;
        readonly IBookingService bookingService;
        readonly ICache cache;
        readonly AuthTokenRepository tokenRepository;
        readonly DealerCache dealerCache;

        public CustomerService(
                IBrandApiService brandApiService,
                IStoreWebService storeWebService,
                IBookingService bookingService,
                ICache cache,
                AuthTokenRepository tokenRepository)
        {
            this.brandApiService = brandApiService;
            this.storeWebService = storeWebService;
            this.cache = cache;
            this.bookingService = bookingService;
            this.tokenRepository = tokenRepository;

            this.dealerCache = new DealerCache(this.brandApiService, this.storeWebService, this.cache);
        }

        public async Task<ProcessDTO> LoginAsync(OperationContext operation)
        {
            return await this.GetCustomerAsync(operation);
        }

        public async Task<ProcessDTO> GetCustomerAsync(OperationContext operation)
        {
            ProcessDTO res = new ProcessDTO()
            {
                creator = operation.principal.Identity.Name,
                created = DateTime.Now,
                customer = new CustomerDTO() { }
            };

            var token = await this.tokenRepository.Get(operation);

            var customer = this.brandApiService.Run<CustomerResponse, Domain.Model.Customer.Customer>(this.PrepareRequest(new CustomerRequest(operation), token));

            if (customer.error == null)
            {
                try
                {
                    MappingProfile.MapperInstance.Map(customer.data, res.customer);
                    res.customer.contracts = new List<ContractDTO>() {
                        new ContractDTO()
                    };

                    MappingProfile.MapperInstance.Map(customer.data.contract, res.customer.contracts[0]);

                    var booked = this.brandApiService.Run<CustomerBookedProductsResponse, Domain.Model.Customer.BookedProduct>(this.PrepareRequest(new CustomerBookedProductsRequest(operation), token));
                    res.customer.contracts[0].bookedProduct = MappingProfile.MapperInstance.Map(booked.data.bookedTariff, new ProductDTO());
                    res.customer.contracts[0].contractStartDate = DateTime.ParseExact(booked.data.bookedTariff.contractStartDate, Defaults.DefaultDateFormatIso, CultureInfo.InvariantCulture);
                    res.customer.contracts[0].contractPeriod = booked.data.bookedTariff.contractPeriod.ToString() + "m";
                    res.customer.contracts[0].bookedProduct.hardwareContracts = booked.data.hardwareContracts;
                    if (booked.data.bookedTariffoptions != null)
                        res.customer.contracts[0].bookedProduct.options =
                                booked.data.bookedTariffoptions.Select(x => MappingProfile.MapperInstance.Map<OptionDTO>(x)).ToList();

                    var bookable = this.brandApiService.Run<CustomerBookableProductsResponse, Domain.Model.Customer.BookableProducts>(this.PrepareRequest(new CustomerBookableProductsRequest(operation), token));
                    res.customer.contracts[0].bookableProducts = ((List<Domain.Model.Store.BookableTariff>)bookable.data.tariffs)
                            .Select(x => MappingProfile.MapperInstance.Map<ProductDTO>(x)).ToList();

                    if (res.customer.market == Easy.Domain.Common.Enums.EMarket.PUA)
                    {
                        res.customer.contracts[0].bookableOptions = ((List<Domain.Model.Store.TariffOption>)bookable.data.options)
                            .Select(x => MappingProfile.MapperInstance.Map<OptionDTO>(x)).ToList();
                    }

                    var promotions = this.brandApiService.Run<CustomerPromotionsResponse, PromotionList>(this.PrepareRequest(new CustomerPromotionsRequest(operation), token));
                    if (promotions.ok)
                    {
                        this.dealerCache.Init(operation.principal).Wait();

                        await this.dealerCache.GetPortfolioForCustomer(res.customer.contracts[0], (List<Promotion>)promotions.data.GetData());
                    }

                    var payment = this.brandApiService.Run<CustomerPaymentResponse, Domain.Model.Customer.Payment>(this.PrepareRequest(new CustomerPaymentRequest(operation), token));
                    if (payment.ok)
                        res.customer.payment = payment.data.ToDTO();

                    var consumption = this.brandApiService.Run<CustomerConsumptionResponse, Domain.Model.Customer.Consumption>(this.PrepareRequest(new CustomerConsumptionRequest(operation), token));
                    if (consumption.error == null)
                        res.customer.contracts[0].consumption = MappingProfile.MapperInstance.Map <ConsumptionDTO>(consumption.data);


                    var documents = this.brandApiService.Run<CustomerDocumentsResponse, Domain.Model.Document.DocumentList>(this.PrepareRequest(new CustomerDocumentsGetRequest(operation), token));
                    if (documents.error == null)
                    {
                        res.customer.documents = new List<DocumentDTO>();

                        documents.data.documents.ForEach(x => res.customer.documents.Add(MappingProfile.MapperInstance.Map(x, new DocumentDTO())));
                    }

                    var consents = this.brandApiService.Run<CustomerConsentsGetResponse, Domain.Model.Consent.Consents>(this.PrepareRequest(new CustomerConsentsRequest(operation, false), token));
                    if (consents.error == null)
                        MappingProfile.MapperInstance.Map(consents.data, res.customer.consents);

                    var gdpr = this.brandApiService.Run<CustomerGdprGetResponse, Domain.Model.Consent.Gdpr>(this.PrepareRequest(new CustomerGdprRequest(operation, false), token));

                    //store it to DB
                    this.bookingService.Auto(res);
                }
                catch (Exception e)
                {
                    throw new EasyException(ErrorCodes.Database.InsertFailed, e);
                }
            }
            else
            {
                res.AppendError(EasyException.FromApi(customer.error));
            }

            return res;
        }

        //public async Task<ProcessDTO> ExecuteOrder(OperationContext operation) {
        //    // todo: dummy login 
        //    var data = operation.model as OrderDTO;
        //    var token = await this.tokenRepository.Get(operation.Clone(new CustomerLogin() { 
        //        username = data.config.msisdn
        //    }));
        //}

        //void AppendPromotionsToContract(ContractDTO contract, List<Domain.Model.Promotion> promotions)
        //{
        //    foreach (var p in promotions)
        //    {
        //        foreach (var t in contract.bookableProducts)
        //        {
        //            if (t.options == null)
        //                t.options = new List<OptionDTO>();

        //            if (p.criteriaTariffIdentifiers.Contains(t.id))
        //            {
        //                t.options.Add(MappingProfile.MapperInstance.Map<OptionDTO>(p));
        //            }
        //        }
        //    }
        //}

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
                this.dealerCache.Init(EasyPrincipal.ForDemo());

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
                    res.customer.contracts[0].bookedProduct.options =
                            booked.bookedTariffoptions.Select(x => MappingProfile.MapperInstance.Map<OptionDTO>(x)).ToList();

                var bookable = JsonConvert.DeserializeObject<Domain.Model.Customer.BookableProducts>(data["bookable"]);
                res.customer.contracts[0].bookableProducts = ((List<Domain.Model.Store.BookableTariff>)bookable.tariffs)
                        .Select(x => MappingProfile.MapperInstance.Map<ProductDTO>(x)).ToList();

                var prom = (List<Promotion>) JsonConvert.DeserializeObject<PromotionList>(data["promotions"]).GetData();
                this.dealerCache.GetPortfolioForCustomer(res.customer.contracts[0], prom);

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
