using Light.Easy.Domain.Data.DTO;
using Light.Easy.Domain.Shared;
using Light.Easy.Domain.Shared.Context;
using Light.Easy.Domain.Shared.Error;
using Light.Easy.Domain.Shared.Utils;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using static Light.Easy.Domain.Shared.Constants;

namespace Light.Easy.Store.Web
{
    public class StoreWebService : IStoreWebService
    {
        public BrandDTO GetBrandPortfolio(string brand)
        {
            var container = ContainerContext.Current.Configuration.GetContainer(Constants.Containers.EPM);

            var res = NetHelper.Get(new NetRequest() { Url = NetPath.Combine(container.Url, "brand/single/" + brand) });

            if (res.StatusCode == System.Net.HttpStatusCode.OK)
            {
                return JsonConvert.DeserializeObject<BrandDTO>(res.Raw);
            }

            throw new EasyException(ErrorCodes.Internal.UnknownError);
        }
    }
}
