namespace Light.Easy.Cable.BusinessLogic.Abstractions
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Cable.Domain.Model;
    using System.Threading.Tasks;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Cable.Domain.Response;
    using Light.Easy.Domain.Common.Enums;
    using System;

    public interface ICableService : IBrandContainerService
    {
        ServiceAddresses GetAddress(OperationContextTyped<Easy.Domain.Shared.Models.Address> context);
        ApiPortfolio GetPortfolio(OperationContext context);
        Marketability GetMarketability(OperationContext context);
        OrderResponse GetOrdersId(OperationContextTyped<ProcessDTO> context);
        IApiResponse<OrderResponse> GetDocuments(OperationContextTyped<ProcessDTO> context);
        DocumentDTO ContractSummary(OperationContext context);
        //Task<OrderDTO> InitiateAsync(OperationContext context);
        //Task<ContractDTO> ConfirmAsync(OperationContext context);
        public Task PublishJournalAsync(Guid contextId,
          EasyPrincipal principal,
          ERequestState status,
          EJournalType type,
          string text);
    }
}
