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
        ServiceAddresses GetAddress(OperationContext context);
        ApiPortfolio GetPortfolio(OperationContext context);
        Marketability GetMarketability(OperationContext context);
        object GetAttachments(OperationContext context);
        DocumentDTO ContractSummary(OperationContext context);

        Task<OrderDTO> InitiateAsync(OperationContext context, Address addr);
        Task<ContractDTO> ConfirmAsync(OperationContext context);
    }
}
