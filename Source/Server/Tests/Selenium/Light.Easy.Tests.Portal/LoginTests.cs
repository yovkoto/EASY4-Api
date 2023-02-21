namespace Light.Easy.Tests.Portal
{
    using Light.Easy.Tests.Portal.Configuration;
    using Microsoft.Extensions.Options;
    using NUnit.Framework;
    using OpenQA.Selenium;
    using OpenQA.Selenium.Support.UI;
    using System;
    using System.Linq;
    using Microsoft.Extensions.DependencyInjection;
    using System.Threading;

    /// <summary>
    /// First test we need to ensure sso login first.
    /// </summary>
    [TestFixture, Order(1)]
    public class LoginTests : BaseChromeWebDriverTest
    {
        [Test, Order(1)]
        public void SsoSuccessLoginTest()
        {
            this.WebDriver.Navigate().GoToUrl(this.Options.PortalUrl);

            this.WebDriverWait.Until(x => this.WebDriver.FindElement(By.Id("username")));

            var txtUsername = this.WebDriver.FindElement(By.Id("username"));
            var txtPassword = this.WebDriver.FindElement(By.Id("password"));

            txtUsername.SendKeys(this.Options.Sso.Username);
            txtPassword.SendKeys(this.Options.Sso.Password);

            var loginBtn = this.WebDriver.FindElement(By.ClassName("aicon"));
            loginBtn.Click();

            this.WebDriverWait.Until(x => this.WebDriver.FindElement(By.Name("tan")));

            var txtTan = this.WebDriver.FindElement(By.Name("tan"));
            txtTan.SendKeys(this.Options.Sso.Tan);

            var loginTanBtn = this.WebDriver.FindElement(By.ClassName("aicon"));
            loginTanBtn.Click();

            this.WebDriverWait.Until(x => this.WebDriver.FindElement(By.Id("app")));
            var app = this.WebDriver.FindElement(By.Id("app"));
            if (!app.GetAttribute("class").Contains("exp"))
            {
                Thread.Sleep(500);
                var expandUserPanel = this.WebDriver.FindElement(By.CssSelector(".action.open"));
                expandUserPanel.Click();
            }

            this.WebDriverWait.Until(x => this.WebDriver.FindElement(By.ClassName("company")));

            Thread.Sleep(2_000);

            var companyHeaderElements = this.WebDriver.FindElements(By.ClassName("company"));

            Assert.That(companyHeaderElements.Select(x => x.Text), Has.Exactly(1).EqualTo(this.Options.Sso.Username));
        }
    }
}