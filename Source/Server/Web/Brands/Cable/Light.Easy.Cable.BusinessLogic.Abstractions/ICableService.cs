namespace Light.Easy.Cable.BusinessLogic.Abstractions
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Cable.Domain.Model;

    public interface ICableService : IBrandContainerService
    {
        ServiceAddresses GetAddress(OperationContext context);
        ApiPortfolio GetPortfolio(OperationContext context);
        Marketability GetMarketability(OperationContext context);
        object GetAttachments(OperationContext context);
    }
}
