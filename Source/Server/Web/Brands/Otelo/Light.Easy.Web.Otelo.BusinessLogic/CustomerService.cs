using Light.Easy.Booking.DataAccess.Abstractions;
using Light.Easy.Brand.Abstractions;
using Light.Easy.Brand.Domain;
using Light.Easy.Domain.Abstractions;
using Light.Easy.Domain.Security;
using Light.Easy.Models.DTO.Booking;
using Light.Easy.Store.Web;
using Light.Easy.Web.Otelo.Domain.Model;
using Light.Easy.Web.Otelo.Domain.Request;
using Light.Easy.Web.Otelo.Domain.Response;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Light.Easy.Web.Otelo.BusinessLogic
{
    internal class CustomerService : BaseService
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

        public async Task<OperationResponse> GetCustomerAsync(OperationContext operation)
        {
            var token = await this.tokenRepository.Get(operation);

            var customer = this.brandApiService.Run<CustomerResponse, Domain.Model.Customer.Customer>(this.PrepareRequest(new CustomerRequest(operation), token));

            var booked = this.brandApiService.Run<CustomerBookedProductsResponse, Domain.Model.Customer.BookedProduct>(this.PrepareRequest(new CustomerBookedProductsRequest(operation), token));

            var bookable = this.brandApiService.Run<CustomerBookableProductsResponse, Domain.Model.Customer.BookableProducts>(this.PrepareRequest(new CustomerBookableProductsRequest(operation), token));

            var consumption = this.brandApiService.Run<CustomerConsumptionResponse, Domain.Model.Customer.Consumption>(this.PrepareRequest(new CustomerConsumptionRequest(operation), token));

            var documents = this.brandApiService.Run<CustomerDocumentsResponse, Domain.Model.Document.DocumentList>(this.PrepareRequest(new CustomerDocumentsGetRequest(operation), token));

            var consents = this.brandApiService.Run<CustomerConsentsGetResponse, Domain.Model.Consent.Consents>(this.PrepareRequest(new CustomerConsentsRequest(operation, false), token));

            var gdpr = this.brandApiService.Run<CustomerGdprGetResponse, Domain.Model.Consent.Gdpr>(this.PrepareRequest(new CustomerGdprRequest(operation, false), token));

            return new OperationResponse();
        }
    }
}
