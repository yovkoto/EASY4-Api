namespace Light.Easy.Brand.Abstractions
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;

    public interface IBrandContainerService
    {
        BrandDTO GetPortfolio(OperationContext context);
    }
}
