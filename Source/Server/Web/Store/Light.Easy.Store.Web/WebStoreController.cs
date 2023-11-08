namespace Light.Easy.Store.Web
{
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Microsoft.AspNetCore.Mvc;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;

    public class WebStoreController : EasyBaseController
    {
        [HttpGet("[action]")]
        public BrandDTO RequestPortfolio()
        {
            var container = ContainerContext.Current.Configuration.GetContainer(Containers.Epm);

            var res = NetHelper.Run(new NetRequest() { Url = NetPath.Combine(container.Url, "brand/" + ContainerContext.Current.Configuration.AppKey) });

            if (res.StatusCode == System.Net.HttpStatusCode.OK)
                return JsonConvert.DeserializeObject<BrandDTO>(res.Raw);

            throw new EasyException(ErrorCodes.Internal.UnknownError);
        }
    }
}
