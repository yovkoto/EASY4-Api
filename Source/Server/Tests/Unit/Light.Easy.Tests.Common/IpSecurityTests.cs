namespace Light.Easy.Tests.Common
{
    using Light.Easy.Domain.Common.Configuration;
    using Xunit;

    public class IpSecurityTests
    {
        private SecurityRuleIp security = new SecurityRuleIp()
        {
            From = "kp",
            Type = EIpRuleType.single,
            Key = "light",
            Ip = new System.Collections.Generic.List<string>()
                {
                    "::1",
                    "127.0.0.1",
                    "212.211.189.136-212.211.189.143",
                    "212.211.206.240-212.211.206.247",
                    "212.211.181.64-212.211.181.71",
                    "212.211.191.96-212.211.191.103"
                }
        };

        [Theory()]
        [InlineData("127.0.0.1")]
        [InlineData("212.211.189.136")]
        [InlineData("212.211.189.137")]
        [InlineData("212.211.189.143")]
        [InlineData("212.211.181.64")]
        [InlineData("212.211.181.68")]
        [InlineData("212.211.181.71")]
        public void SecurityRuleIp_ReturnsTrueForIps(string ip)
        {
            // Assert
            Assert.True(this.security.Validate(ip));
        }

        [Theory()]
        [InlineData(null)]
        [InlineData("127.0.0.2")]
        [InlineData("")]
        [InlineData("     ")]
        [InlineData("212.211.191.95")]
        [InlineData("212.211.181.63")]
        public void SecurityRuleIp_ReturnsFalseForIps(string ip)
        {
            // Assert
            Assert.False(this.security.Validate(ip));
        }
    }
}
