namespace Light.Easy.Web.Vf.BusinessLogic
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Messaging.Abstractions;
    using Light.Easy.Domain.Messaging.Services;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Web.Vf.Domain.Model;
    using MassTransit;
    using static Light.Easy.Domain.Common.Constants;

    public class BaseService
    {
        protected readonly IBus bus;
        protected readonly ICache cache;
        protected readonly IBookingService bookingService;
        protected readonly IJournalService journalService;
        protected readonly IBrandApiService brandApiService;
        protected readonly AuthTokenRepository tokenRepository;
        protected DealerCache dealerCache;

        public BaseService() {}

        public BaseService(
            IBrandApiService brandApiService,
            IBookingService bookingService,
            ICache cache,
            IBus bus)
        {
            this.bus = bus;
            this.cache = cache;
            this.bookingService = bookingService;
            this.brandApiService = brandApiService;

            this.journalService = new JournalBusService(this.bus);
            this.tokenRepository = new AuthTokenRepository(this.brandApiService, this.cache);
        }

        protected IApiRequest PrepareRequest(IApiRequest request, AuthToken authorization = null)
        {
            if (!request.AuthRequired)
                return request;

            if (authorization == null)
                throw new EasyException(ErrorCodes.Customer.CustomerTokenNotProvided);

            this.AppendSecurity(request, authorization);

            return request;
        }

        private void AppendSecurity(IApiRequest request, AuthToken authorization)
        {
            request.Headers ??= new System.Collections.Generic.Dictionary<string, string>();
            request.Headers.Add(Security.Authorization, "Bearer " + authorization.Token.AccessToken);
        }

        public async Task<T> RunWithAuthLocal<T>(
            OperationContext context,
            Func<OperationContext, AuthToken, T> runnable)
        {
            Models.DTO.Booking.ProcessDTO process = await this.bookingService.GetProcessForExistingCustomerAsync(context.Id);
            AuthToken token = await this.tokenRepository.Get(context.Clone(process.GetLogin()));
            context.ClientContext = new ClientContext()
            {
                ClientId = process.Customer.Contracts[0].Msisdn
            };
            return runnable.Invoke(context, token);
        }

        public Task PublishJournalAsync(
            OperationContext context,
            ERequestState status,
            EJournalType type,
            string text)
        {
            return Task.Run(() =>
            {
                this.PublishJournal(context, status, type, text);
            });
        }

        private void PublishJournal(
            OperationContext context,
            ERequestState status,
            EJournalType type,
            string text)
        {
            this.journalService.Publish(context.Principal, new Easy.Domain.Shared.Messaging.JournalBusRequest()
            {
                Username = context.Principal.Username,
                Container = ContainerContext.Current.Configuration.AppKey,
                Status = status,
                OperationId = context.Id,
                Type = type,
                Text = text
            });
        }
    }
}
