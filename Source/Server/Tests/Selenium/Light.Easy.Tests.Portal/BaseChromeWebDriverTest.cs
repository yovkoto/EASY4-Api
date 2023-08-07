namespace Light.Easy.Tests.Portal
{
    using System;
    using Light.Easy.Tests.Portal.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Options;
    using NUnit.Framework;
    using OpenQA.Selenium;
    using OpenQA.Selenium.Support.UI;

    internal abstract class BaseChromeWebDriverTest
    {
        static BaseChromeWebDriverTest()
        {
            Program.Init();
        }

        public BaseChromeWebDriverTest()
        {
            this.WebDriverWait = new WebDriverWait(this.WebDriver, TimeSpan.FromSeconds(15));
        }

        protected IWebDriver WebDriver { get; } = Program.ServicesProvider.GetRequiredService<IWebDriver>();

        protected TestOptions Options { get; } = Program.ServicesProvider.GetRequiredService<IOptions<TestOptions>>().Value;

        protected WebDriverWait WebDriverWait { get; private set; }

        // protected Mock<IMatchService> MockedMatchService => Mock.Get(MatchService);
        [OneTimeSetUp]
        public void Setup()
        {
        }
    }
}