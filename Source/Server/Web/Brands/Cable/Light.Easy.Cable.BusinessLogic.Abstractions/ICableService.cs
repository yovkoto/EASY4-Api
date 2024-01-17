namespace Light.Easy.Cable.BusinessLogic.Abstractions
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Cable.Domain.Model;
    using Light.Easy.Cable.Domain.Response;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Messaging.Responses;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models.CheckAvailability;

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

        AvailabilityBrand AvailabilityGetSync(string addressId);

        Task PublishJournalAsync(
            Guid contextId,
            EasyPrincipal principal,
            ERequestState status,
            EJournalType type,
            string text);
    }
}
