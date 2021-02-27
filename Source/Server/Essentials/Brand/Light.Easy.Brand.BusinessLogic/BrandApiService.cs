using Light.Easy.Brand.Abstractions;
using Light.Easy.Brand.Domain;
using Light.Easy.Domain.Common;
using Light.Easy.Domain.Data.DTO;
using Light.Easy.Domain.Shared.Context;
using Light.Easy.Domain.Shared.Utils;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using static Light.Easy.Domain.Common.Constants;

namespace Light.Easy.Brand.BusinessLogic
{
    public class BrandApiService : IBrandApiService
    {
        public IApiResponse<D> Run<T,D>(IApiRequest request) 
            where T : IApiResponse<D>, new()
        {
            var nr = NetHelper.Run(this.PrepareRequest(request));

            return this.Process<T, D>(nr, request);
        }

        NetRequest PrepareRequest(IApiRequest request) {
            var brandApi = ContainerContext.Current.Configuration
                .Local.Interfaces.Where(x => x.id == ContainerContext.ApiBrand).First();

            NetRequest nr = new NetRequest() { 
                Url = NetPath.Combine(brandApi.url, request.url),
                Data = request.model,
                Method = request.method,
                Headers = request.headers,
                Credentials = string.IsNullOrEmpty(brandApi.username) ? null : new NetCredentials() { 
                    Username = brandApi.username,
                    Password = brandApi.password
                }
            };

            return nr;
        }

        IApiResponse<D> Process<T, D>(NetResult result, IApiRequest request) 
            where T : IApiResponse<D>, new()
        {
            T response = new T();

            if (request.successCodes.ToList().Contains((int)result.StatusCode))
            {
                response = JsonConvert.DeserializeObject<T>(result.Raw);
                //todo : solve smarter
                if (response.data == null) { 
                    response.data = JsonConvert.DeserializeObject<D>(result.Raw);
                }
            }
            else {
                response.error = new Easy.Domain.Shared.Error.EasyException(ErrorCodes.Internal.UnknownApiError);
            }

            return response;
        }
    }
}
