namespace Light.Easy.Web.Otelo.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Security.Cryptography;
    using System.Text;
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.Domain;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Context;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.Otelo.Domain.Model;
    using Light.Easy.Web.Otelo.Domain.Model.Booking;
    using Light.Easy.Web.Otelo.Domain.Model.Consent;
    using Light.Easy.Web.Otelo.Domain.Model.Document;
    using Light.Easy.Web.Otelo.Domain.Request;
    using Light.Easy.Web.Otelo.Domain.Response;
    using Newtonsoft.Json;

    public class OteloBrandService : IBrandContainerService
    {
        readonly IBrandApiService brandApiService;
        readonly IStoreWebService storeWebService;
        readonly ICache cache;
        readonly AuthTokenRepository tokenRepository;

        public OteloBrandService(
            IBrandApiService brandApiService,
            IStoreWebService storeWebService,
            ICache cache)
        {
            this.brandApiService = brandApiService;
            this.storeWebService = storeWebService;
            this.cache = cache;

            this.tokenRepository = new AuthTokenRepository(this.brandApiService, this.cache);
        }

        public async Task<BrandDTO> GetPortfolioAsync(OperationContext context)
        {
            var prodEpm = this.storeWebService.GetBrandPortfolio(ContainerContext.Current.Configuration.AppKey);

            var prodRemotePUC = this.brandApiService.Run<PortfolioResponse, IEnumerable<Tariff>>(new PortfolioRequest(Constants.Otelo.Markets.Credit) { });

            var prodRemotePUA = this.brandApiService.Run<PortfolioResponse, IEnumerable<Tariff>>(new PortfolioRequest(Constants.Otelo.Markets.Credit) { });

            var promotions = this.brandApiService.Run<PromotionsResponse, IEnumerable<Promotion>>(new PromotionsRequest(Constants.Otelo.Markets.Credit, context.principal.VoId) { });

            return prodEpm;
        }

        public async Task<Domain.Model.Customer.Customer> GetCustomer(OperationContext operation)
        {
            Customer c = new Customer();

            var token = await this.tokenRepository.Get(operation);

            var r = this.brandApiService.Run<CustomerResponse, Domain.Model.Customer.Customer>(this.PrepareRequest(new CustomerRequest(operation), token));

            return r.data;
        }

        public void Order(OperationContext operation)
        {
            this.brandApiService.Run<CustomerResponse, Domain.Model.Customer.Customer>(this.PrepareRequest(new OrderRequest(operation)));
        }

        public void ActivationCheck(OperationContext operation)
        {
            this.brandApiService.Run<ActivationCheckResponse, PreactiveCard>(this.PrepareRequest(new ActivationCheckRequest(operation)));
        }

        public IApiResponse<OrderInitiated> ActivationIntiate(OperationContext operation)
        {
            return this.brandApiService.Run<ActivationInitiateResponse, OrderInitiated>(this.PrepareRequest(new ActivationInitiateRequest(operation)));
        }

        public IApiResponse<OrderConfirmed> ActivationConfirm(OperationContext operation)
        {
            return this.brandApiService.Run<ActivationConfirmResponse, OrderConfirmed>(this.PrepareRequest(new ActivationConfirmRequest(operation)));
        }

        public IApiResponse<Document> Document(OperationContext operation)
        {
            return this.brandApiService.Run<DocumentResponse, Document>(this.PrepareRequest(new DocumentRequest(operation)));
        }

        public IApiResponse<Consents> Consents(OperationContext operation)
        {
            return this.brandApiService.Run<ConsentsResponse, Consents>(this.PrepareRequest(new ConsentsRequest(operation)));
        }

        public IApiResponse<Domain.Model.Validation.Address> ValidateAddress(OperationContext operation)
        {
            return this.brandApiService.Run<ValidateAddressResponse, Domain.Model.Validation.Address>(this.PrepareRequest(new ValidateAddressRequest(operation)));
        }

        public IApiResponse<Domain.Model.Validation.Payment> ValidatePayment(OperationContext operation)
        {
            return this.brandApiService.Run<ValidatePaymentResponse, Domain.Model.Validation.Payment>(this.PrepareRequest(new ValidatePaymentRequest(operation)));
        }

        IApiRequest PrepareRequest(IApiRequest request, AuthToken authorization = null)
        {
            if (request.authRequired)
            {
                this.AppendSecurity(request, authorization);
            }

            return request;
        }

        void AppendSecurity(IApiRequest request, AuthToken authorization)
        {
            if (request.headers == null) request.headers = new System.Collections.Generic.Dictionary<string, string>();

            //request.headers.Add(Constants.Security.XChecksum, this.ComputeXToken(request, ""));
            //request.headers.Add(Constants.Security.XToken, authorization.token.accessToken);
            request.headers.Add(Constants.Security.Authorization, "Bearer " + authorization.token.accessToken);
        }

        string ComputeXToken(IApiRequest request, string xtoken)
        {
            SHA1 hash = SHA1CryptoServiceProvider.Create();
            string data = request.model == null ? "" : JsonConvert.SerializeObject(request.model);

            string dataString = string.Format("{0}#{1}#{2}", request.url, xtoken, data);
            byte[] plainTextBytes = Encoding.ASCII.GetBytes(dataString);
            byte[] hashBytes = hash.ComputeHash(plainTextBytes);
            string localChecksum = BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();

            return localChecksum;
        }
    }
}
