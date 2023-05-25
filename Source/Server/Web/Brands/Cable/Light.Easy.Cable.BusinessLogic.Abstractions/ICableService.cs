namespace Light.Easy.Cable.BusinessLogic.Abstractions
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Cable.Domain.Model;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Cable.Domain.Response;
    using Light.Easy.Domain.Common.Enums;
    using System;

    public interface ICableService : IBrandContainerService
    {
        ServiceAddresses GetAddress(OperationContextTyped<Easy.Domain.Shared.Models.Address> context);

        Task<OrderStateResponseRaw> GetOrderState(OperationContext context);

        ApiPortfolio GetPortfolio(OperationContext context);

        LegacyResult GetAvailability(OperationContext context);

        LegacyResult PutAvailability(OperationContext context);

        Task<MarketablityResponseRaw> GetMarketability(OperationContext context);

        IApiResponse<OrderResponse> CreateOrder(OperationContext context);

        IApiResponse<OrderResponse> GetDocuments(OperationContext context);

        DocumentDTO ContractSummary(OperationContext context);

        Task PublishJournalAsync(Guid contextId,
            EasyPrincipal principal,
            ERequestState status,
            EJournalType type,
            string text);
    }
}
