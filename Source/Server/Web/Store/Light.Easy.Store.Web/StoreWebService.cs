namespace Light.Easy.Store.Web
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Context;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Utils;
    using Newtonsoft.Json;

    public class StoreWebService : IStoreWebService
    {
        public BrandDTO GetBrandPortfolio(string brand)
        {
            var container = ContainerContext.Current.Configuration.GetContainer(Constants.Containers.EPM);

            var res = NetHelper.Run(new NetRequest() { Url = NetPath.Combine(container.Url, "brand/single/" + brand) });

            if (res.StatusCode == System.Net.HttpStatusCode.OK)
            {
                return JsonConvert.DeserializeObject<BrandDTO>(res.Raw);
            }

            throw new EasyException(Constants.ErrorCodes.Internal.UnknownError);
        }
    }
}
