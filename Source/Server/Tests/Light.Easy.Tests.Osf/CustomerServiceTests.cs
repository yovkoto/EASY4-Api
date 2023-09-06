namespace Light.Easy.Tests.Osf
{
    using Light.Easy.Cache.BusinessLogic;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Osf.BusinessLogic;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.Settings;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using Moq;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;
    using Xunit;
    using static Light.Easy.Domain.Common.Constants;

    public class CustomerServiceTests
    {
        IOsfCustomerService customerService;

        public CustomerServiceTests()
        {
            var settingsMock = new Mock<IOptionsMonitor<OsfSettings>>();
            var logMock = new Mock<ILogger<OsfCustomerService>>();
            var dealerMock = new Mock<IDealerCache>();
            var httpHelperMock = new Mock<IHttpHelperService>();
            var dummySettings = new OsfSettings()
            {
                CustomerSearch = new APIsSettings()
                {
                    Url = "https://proxy.vf-easy.de:8000/dxlproxy/prod/osfcustomersearch/v3",
                    Headers = new Dictionary<string, string>() { { "Authorization", "Bearer" }, { "x-api-key", "cQznk1MWaRpbOh2F6Ez9411H6UXzY4k2" } }
                },
                InstalledBase = new APIsSettings()
                {
                    Url = "https://proxy.vf-easy.de:8000/dxlproxy/prod/osfpcatexport/v3",
                    Headers = new Dictionary<string, string>() { { "Authorization", "Bearer" }, { "x-api-key", "73s7NGg0FZlHTEYkrVYLHRXkkDpDtXCB" } }
                }
            };

            settingsMock.Setup(x => x.CurrentValue).Returns(dummySettings);
            var options = settingsMock.Object.CurrentValue;
            this.customerService = new OsfCustomerService(logMock.Object, httpHelperMock.Object, settingsMock.Object, dealerMock.Object);
        }

     
        [Fact]
        public async Task GetCustomerByMSISDN_Null_ThrowsException()
        {
            OperationContext context = new OperationContext()
            {
                Id = Guid.NewGuid(),
                Model = new CustomerDTO()
                {
                    Contracts = new List<Domain.Data.DTO.ContractDTO>() { new Domain.Data.DTO.ContractDTO() { Msisdn = "4915202742992" } }
                },
                Data = new OperationData() { ClientIp = "127.0.0.2", UserAgent = "Chrome" },
                Reaction = new OperationReaction() { Type = EOperationResponse.Return, Url = null }
            };

            //it does not work for now  the logic for httphelper mock creation amkes MakeRequest not awaitable always no response 
            var result = await this.customerService.Load(BrandKeys.Vodafone, context);

            Assert.NotNull(result);
            Assert.NotNull(result.CustomerId);
            Assert.NotNull(result.ProductInventory);
            Assert.True(result.ProductInventory.Count > 0);
        }
    }
}
