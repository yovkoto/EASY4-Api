namespace Light.Easy.Store.Web
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Utils;
    using Newtonsoft.Json;

    public class StoreWebService : IStoreWebService
    {
        public BrandDTO GetBrandPortfolio(string brand)
        {
            var container = ContainerContext.Current.Configuration.GetContainer(Constants.Containers.Epm);

            var res = NetHelper.Run(new NetRequest()
            {
                Url = NetPath.Combine(container.Url, "brand/" + brand),
                Headers = new Dictionary<string, string>()
                {
                    { Constants.Security.Authorization, "Bearer " + EasyPrincipal.GetToken(EasyPrincipal.GetSystem()) }
                }
            });

            if (res.StatusCode == System.Net.HttpStatusCode.OK)
            {
                return JsonConvert.DeserializeObject<BrandDTO>(res.Raw);
            }

            throw new EasyException(Constants.ErrorCodes.Internal.UnknownError);
        }

        public AccountDTO GetAccountFullInfo(string voId)
        {
            // var container = ContainerContext.Current.Configuration.Global.Containers.Find(x => x.Key == Constants.Containers.AM);
            var container = "http://localhost:5009";

            var res = NetHelper.Run(new NetRequest()
            {
                Url = NetPath.Combine(container, "account/" + voId),
                Headers = new Dictionary<string, string>()
                {
                    {
                        Constants.Security.Authorization, "Bearer " + EasyPrincipal.GetToken(EasyPrincipal.GetSystem())
                    },
                },
            });

            if (res.StatusCode == System.Net.HttpStatusCode.OK)
            {
                return JsonConvert.DeserializeObject<AccountDTO>(res.Raw);
            }

            throw new EasyException(Constants.ErrorCodes.Internal.UnknownError);
        }
    }
}
