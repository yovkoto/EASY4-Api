namespace Light.Easy.Brand.Abstractions
{
    using Light.Easy.Domain.Data.DTO;
    using System.Security.Principal;

    public interface IPortfolioService
    {
        BrandDTO Prepare(IPrincipal principal);

        /// <summary>
        /// Will apply some logic to the default EPM setings of a brand
        /// </summary>
        /// <param name="portfolio"></param>
        BrandDTO Apply(BrandDTO portfolio);
    }
}
