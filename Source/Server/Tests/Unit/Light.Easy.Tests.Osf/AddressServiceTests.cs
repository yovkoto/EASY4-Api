namespace Light.Easy.Tests.Osf
{
    using Easy.Osf.BusinessLogic;
    using Easy.Osf.BusinessLogic.Abstractions;
    using Easy.Osf.Domain.Settings;
    using Light.Easy.Domain.Common.Models;
    using Microsoft.Extensions.Options;
    using Moq;
    using System.Collections.Generic;

    public class AddressServiceTests
    {
        private readonly Mock<IHttpHelperService> mockHttpHelperService;
        private readonly AddressService service;

        public AddressServiceTests()
        {
            var settingsMock = new Mock<IOptionsMonitor<OsfSettings>>();
            var dummySettings = new OsfSettings
            {
                CustomerSearch = new APIsSettings
                {
                    Url = "https://proxy.vf-easy.de:8000/dxlproxy/prod/osfcustomersearch/v3",
                    Headers = new Dictionary<string, string> { { "Authorization", "Bearer" }, { "x-api-key", "cQznk1MWaRpbOh2F6Ez9411H6UXzY4k2" } }
                },
                InstalledBase = new APIsSettings
                {
                    Url = "https://proxy.vf-easy.de:8000/dxlproxy/prod/osfpcatexport/v3",
                    Headers = new Dictionary<string, string> { { "Authorization", "Bearer" }, { "x-api-key", "73s7NGg0FZlHTEYkrVYLHRXkkDpDtXCB" } }
                }
            };
            settingsMock.Setup(x => x.CurrentValue).Returns(dummySettings);
            mockHttpHelperService = new Mock<IHttpHelperService>();
            service = new AddressService(settingsMock.Object, mockHttpHelperService.Object);
        }

        /*        [Fact]
                public async Task GetAddress_CallsHttpHelperServiceWithCorrectParameters()
                {
                    var model = new AddressRequestModel();
                    var sharedUrl = "http://sharedurl.com";

                    var result = await service.GetAddress(model, sharedUrl);

                    Assert.NotNull(result);
                }*/

        /*        [Fact]
                public async Task GetCity_ReturnsCorrectCities_WhenCityIsSpecified()
                {
                    var model = new AddressRequestModel { city = "Katharinenberg" };
                    var expectedResponse = new ApiResponse
                    {
                        Data = new AddressResponseModel
                        {
                            cities = new List<City>
                            {
                                new City { city = "Katharinenberg", zip = "99988" }
                            }
                        }
                    };

                    var json = JsonSerializer.Serialize(expectedResponse.Data);
                    await File.WriteAllTextAsync("./Data/cities.json", json);

                    var result = await service.GetCity(model);

                    Assert.NotNull(result.Data);
                    File.Delete("./Data/cities.json"); 
                }

                [Fact]
                public async Task GetCity_ReturnsCorrectCities_WhenZipIsSpecified()
                {
                    var model = new AddressRequestModel { zip = "99988", city = "Katharinenberg" };
                    var expectedResponse = new ApiResponse
                    {
                        Data = new AddressResponseModel
                        {
                            cities = new List<City>
                            {
                                new City { city = "Katharinenberg", zip = "99988" }
                            }
                        }
                    };

                    var json = JsonSerializer.Serialize(expectedResponse.Data);
                    await File.WriteAllTextAsync("./Data/cities.json", json);

                    var result = await service.GetCity(model);

                    Assert.NotNull(result.Data);
                    File.Delete("./Data/cities.json");
                }*/
    }
}
