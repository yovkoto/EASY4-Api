namespace Light.Easy.Tests.Portal.Configuration
{
    internal class TestOptions
    {
        public string PortalUrl { get; set; }

        public ContractSummaryTestOptions ContractSummaryTestOptions { get; set; }

        public ActivationTestOptions ActivationTestOptions { get; set; }

        public SsoConfiguration Sso { get; set; }
    }
}
