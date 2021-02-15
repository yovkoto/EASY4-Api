using Light.Easy.Domain.Data.DTO;
using Light.Easy.Domain.Shared;
using Light.Easy.Domain.Shared.Context;
using Light.Easy.Domain.Shared.Error;
using Light.Easy.Domain.Shared.Utils;
using Light.Easy.Domain.Web.Mvc;
using Newtonsoft.Json;
using static Light.Easy.Domain.Common.Constants;

namespace Light.Easy.Store.Web
{
    public class WebStoreController : EasyBaseController
    {
        public BrandDTO RequestPortfolio()
        {
            var container = ContainerContext.Current.Configuration.GetContainer(Containers.EPM);

            var res = NetHelper.Get(new NetRequest() { Url = NetPath.Combine(container.Url, "brand/single/" + ContainerContext.Current.Configuration.AppKey) });

            if (res.StatusCode == System.Net.HttpStatusCode.OK)
            {
                return JsonConvert.DeserializeObject<BrandDTO>(res.Raw);
            }

            throw new EasyException(ErrorCodes.Internal.UnknownError);
        }
    }
}
