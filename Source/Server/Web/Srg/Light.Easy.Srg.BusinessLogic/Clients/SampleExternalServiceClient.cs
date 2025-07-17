namespace Light.Easy.Srg.BusinessLogic.Clients
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Messaging.Services;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Srg.BusinessLogic.Abstractions;
    using Light.Easy.Store.Web;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Threading.Tasks;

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


        // maybe we will have
        public Task<ProcessDTO> GetCustomerAsync(OperationContext context) => throw new NotImplementedException();

        // maybe we will have
        public Task<BrandDTO> GetPortfolioAsync(OperationContext context) => throw new NotImplementedException();

        Task<OrderDTO> IBrandContainerService.InitiateAsync(OperationContext context) => throw new NotImplementedException();

        public Task<ContractDTO> ConfirmAsync(OperationContext context)
        {
            return Task.FromResult<ContractDTO>(null);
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
