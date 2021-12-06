namespace Light.Easy.Cable.BusinessLogic.Abstractions
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Cable.Domain.Model;
    using System.Threading.Tasks;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Domain.Data.DTO;

    public interface ICableService : IBrandContainerService
    {
        ServiceAddresses GetAddress(OperationContextTyped<Easy.Domain.Shared.Models.Address> context);
        ApiPortfolio GetPortfolio(OperationContext context);
        Marketability GetMarketability(OperationContext context);
        DocumentDTO ContractSummary(OperationContext context);
        Task<OrderDTO> InitiateAsync(OperationContext context);
        Task<ContractDTO> ConfirmAsync(OperationContext context);
    }
}
