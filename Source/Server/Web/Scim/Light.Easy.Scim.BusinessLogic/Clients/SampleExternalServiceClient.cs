namespace Light.Easy.Scim.BusinessLogic.Clients
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Messaging.Services;
    using Light.Easy.Domain.Security;
    using Light.Easy.Scim.BusinessLogic.Abstractions;
    using Light.Easy.Scim.Domain.Classes.DTO.External.Requests;
    using Light.Easy.Scim.Domain.Classes.DTO.External.Responses;
    using Light.Easy.Scim.Domain.Classes.DTO.External.Responses.ValidateOrderConstraints;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.Support.Abstractions;
    using MassTransit;
    using Microsoft.Extensions.Logging;

    public class SampleExternalServiceClient : BaseClient, ISampleExternalServiceClient
    {
        private readonly IBrandApiService brandApiService;
        private readonly IStoreWebService storeWebService;
        private readonly ILogger logger;
        private readonly ICache cache;
        private readonly IBus bus;
        private readonly JournalBusService journalService;

        public SampleExternalServiceClient(IBrandApiService brandApiService, IStoreWebService storeWebService, ILogger<SampleExternalServiceClient> logger, ICache cache, IBus bus)
        {
            this.brandApiService = brandApiService;
            this.storeWebService = storeWebService;
            this.logger = logger;
            this.cache = cache;
            this.bus = bus;
            journalService = new JournalBusService(this.bus);
        }

        public async Task<AvailabilityResponseRaw> GetAvailabilityAsync(OperationContext operation)
        {
            var response = await brandApiService.RunAsync<AvailabilityProductsResponse, AvailabilityResponseRaw>(this.PrepareRequest(new GetAvailabilityRequest(operation)));

            return response.Data;
        }

        public async Task<ValidateOrderConstraintsReponseRaw> ValidateOrderConstraintsAsync(OperationContext operation)
        {
            var response = await brandApiService.RunAsync<ValidateOrderConstraintsExternalResponse, ValidateOrderConstraintsReponseRaw>(this.PrepareRequest(new ValidateOrderConstraintsApiRequest(operation)));

            return response.Data;
        }

        // maybe we will have
        public Task<ProcessDTO> GetCustomerAsync(OperationContext context) => throw new NotImplementedException();

        // maybe we will have
        public Task<BrandDTO> GetPortfolioAsync(OperationContext context) => throw new NotImplementedException();

        Task<OrderDTO> IBrandContainerService.InitiateAsync(OperationContext context) => throw new NotImplementedException();

        public async Task<ContractDTO> ConfirmAsync(OperationContext context)
        {
            return null;
        }


        public Task PublishJournalAsync(
           Guid contextId,
           EasyPrincipal principal,
           ERequestState status,
           EJournalType type,
           string text)
        {
            return Task.Run(() =>
            {
                PublishJournal(contextId, principal, status, type, text);
            });
        }

        private void PublishJournal(
            Guid contextId,
            EasyPrincipal principal,
            ERequestState status,
            EJournalType type,
            string text)
        {
            journalService.Publish(principal, new Easy.Domain.Shared.Messaging.JournalBusRequest()
            {
                Username = principal.Username,
                Container = ContainerContext.Current.Configuration.AppKey,
                Status = status,
                OperationId = contextId,
                Type = type,
                Text = text
            });
        }

    }
}
