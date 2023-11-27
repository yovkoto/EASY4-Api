namespace Light.Easy.Tests.Common
{
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Shared.Utils;
    using System.Net;
    using System.Net.Http;
    using Xunit;

    public class NetHelperTests
    {
        [Fact]
        public void NetHelper_ValidHttpsGetResponse()
        {
            // Arrange
            ContainerContext.Current = new ContainerContext(new Domain.Common.Configuration.EasyConfiguration());
            var res = NetHelper.Run(new NetRequest()
            {
                FollowRedirect = true, // if not true it will generate WebException ex -> Moved permenent 301
                Method = System.Net.Http.HttpMethod.Get,
                Url = "https://google.com"
            });

            // Assert
            Assert.True(res.StatusCode.HasFlag(System.Net.HttpStatusCode.OK));
        }

        [Fact]
        public void NetHelper_ValidHttpsGetResponseToOurProxies()
        {
            // Arrange
            ContainerContext.Current = new ContainerContext(new Domain.Common.Configuration.EasyConfiguration());

            // Act
            NetResult resTestProxy = this.MakeExampleGetToProxy("https://proxy.tradelight.net:8000");
            NetResult resProdProxy = this.MakeExampleGetToProxy("https://proxy.vf-easy.de:8000");

            // Assert
            Assert.True(resTestProxy.StatusCode.HasFlag(System.Net.HttpStatusCode.OK) && resProdProxy.StatusCode.HasFlag(System.Net.HttpStatusCode.OK));
        }

        private NetResult MakeExampleGetToProxy(string url)
        {
            return NetHelper.Run(new NetRequest()
            {
                FollowRedirect = true, // if not true it will generate WebException ex -> Moved permenent 301
                Method = System.Net.Http.HttpMethod.Get,
                Url = url
            });
        }
    }
}
