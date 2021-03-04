namespace Light.Easy.Brand.Abstractions
{
    using System.Security.Principal;
    using Light.Easy.Domain.Data.DTO;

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
