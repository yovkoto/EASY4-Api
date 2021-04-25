namespace Light.Easy.Web.Otelo.BusinessLogic
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Messaging.Abstractions;
    using Light.Easy.Domain.Messaging.Services;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Context;
    using Light.Easy.Web.Otelo.Domain.Model;
    using MassTransit;
    using System;
    using System.Threading.Tasks;

    public class BaseService
    {
        protected readonly IBookingService bookingService;
        protected readonly IBrandApiService brandApiService;
        protected readonly ICache cache;
        protected readonly AuthTokenRepository tokenRepository;
        protected readonly IJournalService journalService;
        protected readonly IBus bus;

        // todo: sm with DI
        protected DealerCache dealerCache;

        public BaseService() { }

        public BaseService(
            IBrandApiService brandApiService,
            IBookingService bookingService,
            ICache cache,
            IBus bus)
        {
            this.bookingService = bookingService;
            this.brandApiService = brandApiService;
            this.cache = cache;
            this.bus = bus;

            this.journalService = new JournalBusService(this.bus);

            this.tokenRepository = new AuthTokenRepository(this.brandApiService, this.cache);
        }

        protected IApiRequest PrepareRequest(IApiRequest request, AuthToken authorization = null)
        {
            if (request.AuthRequired)
            {
                this.AppendSecurity(request, authorization);
            }

            return request;
        }

        protected void AppendSecurity(IApiRequest request, AuthToken authorization)
        {
            if (request.Headers == null)
                request.Headers = new System.Collections.Generic.Dictionary<string, string>();

            request.Headers.Add(Constants.Security.Authorization, "Bearer " + authorization.Token.AccessToken);
        }

        public async Task<T> RunWithAuth<T>(OperationContext context,
            Func<OperationContext, AuthToken, T> runnable)
        {
            //load the process for this customer
            var process = await this.bookingService.GetProcessForExistingCustomerAsync(context.Id);

            //get token
            var token = await this.tokenRepository.Get(context.Clone(process.GetLogin()));

            // append the client-context to context so it is accessible in further operations
            context.ClientContext = new ClientContext()
            {
                ClientId = process.Customer.Contracts[0].Msisdn
            };

            //run the function with auth
            return runnable.Invoke(context, token);
        }

        public Task PublishJournalAsync(OperationContext context,
            ERequestState status,
            EJournalType type,
            string text)
        {
            return Task.Run(() =>
            {
                this.PublishJournal(context, status, type, text);
            });
        }

        public void PublishJournal(OperationContext context,
            ERequestState status,
            EJournalType type,
            string text) {

            this.journalService.Publish(context.Principal, new Easy.Domain.Shared.Messaging.JournalBusRequest()
            {
                username = context.Principal.Username,
                container = ContainerContext.Current.Configuration.AppKey,
                status = status,
                operationId = context.Id,
                type = type,
                text = text
            });
        }
    }
}
