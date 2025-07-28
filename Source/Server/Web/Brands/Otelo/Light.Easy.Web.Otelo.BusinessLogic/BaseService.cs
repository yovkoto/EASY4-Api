namespace Light.Easy.Web.Otelo.BusinessLogic
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Messaging.Abstractions;
    using Light.Easy.Domain.Messaging.Services;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Web.Otelo.Domain.Model;
    using MassTransit;
    using System;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class BaseService
    {
        protected readonly IBookingService bookingService;
        protected readonly IBrandApiService brandApiService;
        protected readonly ICache cache;
        protected readonly AuthTokenRepository tokenRepository;
        protected readonly IJournalService journalService;
        protected readonly IBus bus;
        protected DealerCache dealerCache;

        public BaseService()
        {
        }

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

        protected IApiRequest PrepareRequest(IApiRequest request, AuthToken authorization = null, bool isBasicToken = false)
        {
            if (request.AuthRequired)
            {
                if (authorization == null)
                {
                    throw new EasyException(ErrorCodes.Customer.CustomerTokenNotProvided);
                }

                AppendSecurity(request, authorization, isBasicToken);
            }

            return request;
        }

        private static void AppendSecurity(IApiRequest request, AuthToken authorization, bool isBasicToken)
        {
            request.Headers ??= new System.Collections.Generic.Dictionary<string, string>();
            if (isBasicToken)
            {
                request.Headers.Add(Security.Authorization, "Basic " + authorization.Token.AccessToken);
            }
            else
            {
                request.Headers.Add(Security.Authorization, "Bearer " + authorization.Token.AccessToken);
            }
        }

        /// <summary>
        /// Will execute an api request with the context of the logged in user.
        /// The operationContext.id represents the id of the internal loggin process
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="context"></param>
        /// <param name="runnable"></param>
        /// <returns></returns>
        public async Task<T> RunWithAuthLocal<T>(
            OperationContext context,
            Func<OperationContext, AuthToken, T> runnable)
        {
            // load the process for this customer
            var process = await this.bookingService.GetProcessForExistingCustomerAsync(context.Id);

            // get token
            var token = await this.tokenRepository.Get(context.Clone(process.GetLogin()));

            // append the client-context to context so it is accessible in further operations
            context.ClientContext = new ClientContext()
            {
                ClientId = process.Customer.Contracts[0].Msisdn
            };

            // run the function with auth
            return runnable.Invoke(context, token);
        }

        /// <summary>
        /// Will execute an api rtequest in the context of the customer. Customer should be provided within the context.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="context" see></param>
        /// <param name="runnable"></param>
        /// <returns></returns>
        public async Task<T> RunWithAuthDirect<T>(
            OperationContext context,
            Func<OperationContext, AuthToken, T> runnable)
        {
            if (context.ClientContext == null)
            {
                throw new EasyException(ErrorCodes.Internal.AuthorizationNoContext);
            }

            // get token
            // gp: added client password and login type if present in order to be able to authenticate user in front of magma if no cache is stored
            var token = await this.tokenRepository.Get(context.Clone(new CustomerLogin()
            {
                Username = context.ClientContext.ClientId,
                Password = context.ClientContext.ClientPass,
                Type = context.ClientContext.LoginType,
            }));

            // run the function with auth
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

        public void PublishJournal(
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
