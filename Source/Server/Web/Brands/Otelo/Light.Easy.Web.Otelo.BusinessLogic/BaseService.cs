namespace Light.Easy.Web.Otelo.BusinessLogic
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.Domain.Model;
    using System;
    using System.Threading.Tasks;

    public class BaseService
    {
        protected readonly IBookingService bookingService;
        protected readonly IBrandApiService brandApiService;
        protected readonly ICache cache;
        protected readonly AuthTokenRepository tokenRepository;

        // todo: sm with DI
        protected DealerCache dealerCache;

        public BaseService() { }

        public BaseService(
            IBrandApiService brandApiService,
            IBookingService bookingService,
            ICache cache)
        {
            this.bookingService = bookingService;
            this.brandApiService = brandApiService;
            this.cache = cache;

            this.tokenRepository = new AuthTokenRepository(this.brandApiService, this.cache);
        }

        protected IApiRequest PrepareRequest(IApiRequest request, AuthToken authorization = null)
        {
            if (request.authRequired)
            {
                this.AppendSecurity(request, authorization);
            }

            return request;
        }

        protected void AppendSecurity(IApiRequest request, AuthToken authorization)
        {
            if (request.headers == null)
                request.headers = new System.Collections.Generic.Dictionary<string, string>();

            request.headers.Add(Constants.Security.Authorization, "Bearer " + authorization.token.accessToken);
        }

        public async Task<T> RunWithAuth<T>(OperationContext context,
            Func<OperationContext, AuthToken, T> runnable)
        {
            //load the process for this customer
            var process = await this.bookingService.GetProcessForExistingCustomerAsync(context.id);

            //get token
            var token = await this.tokenRepository.Get(context.Clone(process.GetLogin()));

            // append the client-context to context so it is accessible in further operations
            context.clientContext = new ClientContext()
            {
                clientId = process.customer.contracts[0].msisdn
            };

            //run the function with auth
            return runnable.Invoke(context, token);
        }

    }
}
