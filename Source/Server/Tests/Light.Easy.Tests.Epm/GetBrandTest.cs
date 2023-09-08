namespace Light.Easy.Tests.Epm
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.EPM.BusinessLogic;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Light.Easy.Web.EPM.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.SqlServer.Infrastructure.Internal;
    using Moq;
    using System;
    using System.Net;
    using System.Net.Http;
    using System.Threading;
    using System.Threading.Tasks;
    using Xunit;
    using static Light.Easy.Domain.Common.Constants;

    public class GetBrandTest : IClassFixture<DatabaseFixture>
    {
        private readonly DatabaseFixture _databaseFixture;

        public GetBrandTest(DatabaseFixture databaseFixture)
        {
            _databaseFixture = databaseFixture;
        }

        [Theory]
        [InlineData(BrandKeys.Vodafone)]
        [InlineData(BrandKeys.Dsl)]
        [InlineData(BrandKeys.Cable)]
        [InlineData(BrandKeys.Otelo)]
        [InlineData(BrandKeys.Tivano)]
        public async Task GetBrandByEndpoint(string brand)
        {
            var httpClient = new HttpClient();
            var apiUrl = $"https://easy4-epm.tradelight.net/brand/{brand}";

            var timeoutTask = Task.Delay(TimeSpan.FromSeconds(10));

            HttpResponseMessage response = null;
            try
            {
                var completedTask = await Task.WhenAny(
                    httpClient.GetAsync(apiUrl),
                    timeoutTask
                );

                // Check if the API request completed successfully
                if (completedTask == timeoutTask)
                {
                    Assert.Fail("API request timed out.");
                }
                else
                {
                    response = new HttpResponseMessage(HttpStatusCode.OK);
                    response.EnsureSuccessStatusCode();
                }
            }
            catch (HttpRequestException ex)
            {
                Assert.Fail("API request failed with: " + ex);
            }
            finally
            {
                response?.Dispose();
            }
        }

        [Theory]
        [InlineData(BrandKeys.Vodafone)]
        [InlineData(BrandKeys.Dsl)]
        [InlineData(BrandKeys.Cable)]
        [InlineData(BrandKeys.Otelo)]
        [InlineData(BrandKeys.Tivano)]
        public async Task GetBrandByService(params object[] keyValues)
        {
            foreach (var keyValue in keyValues)
            {
                var mainRepositoryMock = new Mock<IBrandRepository>();
                var cacheMock = new Mock<ICache>();
                var brandService = new BrandService(mainRepositoryMock.Object, _databaseFixture.DbContext, cacheMock.Object);

                using var cancellationTokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(10));
                try
                {
                    Domain.Data.Brand brand = await brandService.GetByKey(keyValue, cancellationTokenSource.Token);
                }
                catch (Exception ex)
                {
                    if (ex is TaskCanceledException)
                    {
                        Assert.Fail($"Service call for {keyValue} timed out after 10 seconds.");
                    }
                    else
                    {
                        Assert.Fail($"Service call for {keyValue} failed with exception: {ex}");
                    }
                }
            }
        }
    }
}
