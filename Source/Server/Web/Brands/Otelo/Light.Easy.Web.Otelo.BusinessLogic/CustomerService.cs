using AutoMapper;
using Light.Easy.Booking.DataAccess.Abstractions;
using Light.Easy.Brand.Abstractions;
using Light.Easy.Brand.Domain;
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
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading.Tasks;

namespace Light.Easy.Web.Otelo.BusinessLogic
{
    internal class CustomerService : BaseService, ICustomerService
    {
        readonly IBrandApiService brandApiService;
        readonly IStoreWebService storeWebService;
        readonly IBookingService bookingService;
        readonly ICache cache;
        readonly AuthTokenRepository tokenRepository;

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
            this.tokenRepository = tokenRepository;
        }

        public async Task<ProcessDTO> LoginAsync(OperationContext operation) {
            return await this.GetCustomerAsync(operation);
        }

        public async Task<ProcessDTO> GetCustomerAsync(OperationContext operation)
        {
            ProcessDTO res = new ProcessDTO()
            {
                creator = operation.principal.Identity.Name,
                customer = new CustomerDTO() { }
            };

            var token = await this.tokenRepository.Get(operation);

            var customer = this.brandApiService.Run<CustomerResponse, Domain.Model.Customer.Customer>(this.PrepareRequest(new CustomerRequest(operation), token));

            if (customer.error == null)
            {
                try
                {
                    MappingProfile.MapperInstance.Map(customer.data, res.customer);
                    res.customer.contracts = new List<Light.Easy.Domain.Data.DTO.ContractDTO>() {
                        MappingProfile.MapperInstance.Map(customer.data.contract, new Light.Easy.Domain.Data.DTO.ContractDTO())
                    };

                    var booked = this.brandApiService.Run<CustomerBookedProductsResponse, Domain.Model.Customer.BookedProduct>(this.PrepareRequest(new CustomerBookedProductsRequest(operation), token));
                    res.customer.contracts[0].bookedProduct = MappingProfile.MapperInstance.Map(booked.data.bookedTariff, new ProductDTO());

                    var bookable = this.brandApiService.Run<CustomerBookableProductsResponse, Domain.Model.Customer.BookableProducts>(this.PrepareRequest(new CustomerBookableProductsRequest(operation), token));
                    res.customer.contracts[0].bookableProducts = ((List<Light.Easy.Web.Otelo.Domain.Model.Store.Tariff>)bookable.data.tariffs)
                        .Select(x => MappingProfile.MapperInstance.Map(x, new Light.Easy.Domain.Data.DTO.ProductDTO())).ToList();

                    var consumption = this.brandApiService.Run<CustomerConsumptionResponse, Domain.Model.Customer.Consumption>(this.PrepareRequest(new CustomerConsumptionRequest(operation), token));

                    var documents = this.brandApiService.Run<CustomerDocumentsResponse, Domain.Model.Document.DocumentList>(this.PrepareRequest(new CustomerDocumentsGetRequest(operation), token));

                    var consents = this.brandApiService.Run<CustomerConsentsGetResponse, Domain.Model.Consent.Consents>(this.PrepareRequest(new CustomerConsentsRequest(operation, false), token));

                    var gdpr = this.brandApiService.Run<CustomerGdprGetResponse, Domain.Model.Consent.Gdpr>(this.PrepareRequest(new CustomerGdprRequest(operation, false), token));
                }
                catch (Exception e) {
                    Console.WriteLine(e);
                }
            }
            else
            {
                res.AppendError(EasyException.FromApi(customer.error));
            }

            return res;
        }
    }
}
