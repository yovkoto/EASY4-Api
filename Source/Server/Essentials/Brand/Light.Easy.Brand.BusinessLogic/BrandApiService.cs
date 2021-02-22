using Light.Easy.Brand.Abstractions;
using Light.Easy.Brand.Domain;
using Light.Easy.Domain.Data.DTO;
using Light.Easy.Domain.Shared.Context;
using Light.Easy.Domain.Shared.Utils;
using System;
using System.Linq;

namespace Light.Easy.Brand.BusinessLogic
{
    public class BrandApiService : IBrandApiService
    {
        public IApiResponse Run(IApiRequest request)
        {
            var nr = NetHelper.Run(this.PrepareRequest(request));

            return null;
        }

        NetRequest PrepareRequest(IApiRequest request) {
            var brandApi = ContainerContext.Current.Configuration
                .Local.Interfaces.Where(x => x.id == ContainerContext.ApiBrand).First();

            NetRequest nr = new NetRequest() { 
                Url = NetPath.Combine(brandApi.url, request.url),
                Data = request.model
            };

            return nr;
        }
    }
}
