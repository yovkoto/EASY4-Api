namespace Light.Easy.Osf.BusinessLogic
{
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.AddressModels;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Light.Easy.Osf.Domain.CustomerSearchModels;
    using Light.Easy.Osf.Domain.Settings;
    using Microsoft.Extensions.Options;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    internal class AddressService : IAddressService
    {
        private readonly OsfSettings settings;
        private readonly IHttpHelperService httpHelperService;

        public AddressService(
            IOptionsMonitor<OsfSettings> settings,
            IHttpHelperService httpHelperService)
        {
            this.settings = settings.CurrentValue ?? throw new ArgumentNullException(nameof(settings));
            this.httpHelperService = httpHelperService;
        }

        public async Task<ApiResponse> GetAddress(AddressRequestModel model, string sharedUrl)
            => await this.httpHelperService.MakeRequest<AddressResponseModel>(model, settings.Address, sharedUrl,
                default, Easy.Domain.Common.Enums.ECashType.vodafonAuthToken);

        public async Task<ApiResponse> GetCity(AddressRequestModel model)
        {
            ApiResponse apiResponse = new ApiResponse();
            var res = JsonConvert.DeserializeObject<AddressResponseModel>(await File.ReadAllTextAsync($"./Data/cities.json"));
            if (!string.IsNullOrEmpty(model.city))
            {
                var city = model.city.TrimStart().TrimEnd().ToLower();
                apiResponse.Data = res.cities.Where(x => x.city
                    .TrimStart().TrimEnd().ToLower()
                    .StartsWith(city)).Select(x => x).ToList();
            }
            if (!string.IsNullOrEmpty(model.zip))
            {
                var zip = model.zip.TrimStart().TrimEnd().ToLower();
                apiResponse.Data = res.cities.Where(x => x.zip
                    .TrimStart().TrimEnd().ToLower()
                    .StartsWith(zip)).Select(x => x).ToList();
            }
            return apiResponse;
        }
    }
}

