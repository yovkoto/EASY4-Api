using Light.Easy.Brand.BusinessLogic;
using Light.Easy.Cache.Redis;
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
            OteloBrandService brandOtelo = new OteloBrandService(new BrandApiService(), new StoreWebService(), new Cache());

            var principal = EasyPrincipal.ForDemo();

            var portfolio = brandOtelo.GetPortfolio(principal);

            var customer = brandOtelo.GetCustomer(principal, new Light.Easy.Brand.Domain.CustomerLogin() { 
                username = "491723120289",
                password = "wxo12345",
                type = Light.Easy.Domain.Common.Enums.ECustomerLoginType.password
            });
        }
    }
}
