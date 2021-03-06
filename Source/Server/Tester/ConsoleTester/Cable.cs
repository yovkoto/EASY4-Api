namespace ConsoleTester
{
    using System.Threading.Tasks;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Security;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.Cable.BusinessLogic;

    public class CableTester : TesterBase
    {
        public CableTester() : base("cable") { }

        public override async Task Run()
        {
            CableBrandService brand = new CableBrandService(new BrandApiService(null), new StoreWebService(), default);

            var op = new OperationContext()
            {
                principal = EasyPrincipal.ForDemo()
        };

            brand.GetPortfolio(op);
        }
    }
}
