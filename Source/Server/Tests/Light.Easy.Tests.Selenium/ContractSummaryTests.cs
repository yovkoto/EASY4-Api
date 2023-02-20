namespace Light.Easy.Tests.Selenium
{
    using NUnit.Framework;
    using OpenQA.Selenium;
    using OpenQA.Selenium.Chrome;

    public class ContractSummaryTests
    {
        IWebDriver webDriver;

        [SetUp]
        public void Setup()
        {
            ChromeOptions options = new ChromeOptions();

            // options.AddArgument("--no-sandbox");
            options.AddArgument("--headless"); //!!!should be enabled for Jenkins
            // options.AddArgument("--disable-dev-shm-usage"); //!!!should be enabled for Jenkins
            // options.AddArgument("--window-size=1920x1080"); //!!!should be enabled for Jenkins

            webDriver = new ChromeDriver(options);
            webDriver.Navigate().GoToUrl("https://vf-easy.de");
        }

        [Test]
        public void RecievedContractSummaryTest() { }

        [TearDown]
        public void TearDown()
        {
            webDriver.Quit();
        }
    }
}
