using Light.Easy.Brand.BusinessLogic;
using Light.Easy.Domain.Security;
using Light.Easy.Store.Web;
using Light.Easy.Web.Otelo.BusinessLogic;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace ConsoleTester
{
    public class OteloTester : TesterBase
    {
        public OteloTester() : base("otelo") { }

        public override void Run() {
            OteloBrandService brandOtelo = new OteloBrandService(new BrandApiService(), new StoreWebService());

            var portfolio = brandOtelo.GetPortfolio(EasyPrincipal.ForDemo());
        }
    }
}
