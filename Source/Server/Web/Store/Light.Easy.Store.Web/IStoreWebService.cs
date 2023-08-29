namespace Light.Easy.Store.Web
{
    using Light.Easy.Domain.Data.DTO;

    public interface IStoreWebService
    {
        public BrandDTO GetBrandPortfolio(string brand);

        public AccountDTO GetAccountFullInfo(string voId);
    }
}
