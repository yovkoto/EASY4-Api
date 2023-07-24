namespace Light.Easy.Store.Web
{
    using Light.Easy.Domain.Data.DTO;

    public interface IStoreWebService
    {
        BrandDTO GetBrandPortfolio(string brand);

        public AccountDTO GetAccountFullInfo(string voId);
    }
}
