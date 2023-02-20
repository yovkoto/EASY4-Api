using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;

namespace Light.Easy.Tests.Selenium
{
    public class Tests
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
        public void SsoSuccessLoginTest()
        {
            WebDriverWait webDriverWait = new WebDriverWait(webDriver, TimeSpan.FromSeconds(10)); // seconds
            webDriverWait.Until(x => webDriver.FindElement(By.Id("username")));

            var txtUsername = webDriver.FindElement(By.Id("username"));
            var txtPassword = webDriver.FindElement(By.Id("password"));

            txtUsername.SendKeys("99999999-004");
            txtPassword.SendKeys("!!As2345");

            var loginBtn = webDriver.FindElement(By.ClassName("aicon"));
            loginBtn.Click();

            webDriverWait.Until(x => webDriver.FindElement(By.Name("tan")));

            var txtTan = webDriver.FindElement(By.Name("tan"));
            txtTan.SendKeys("211276");

            var loginTanBtn = webDriver.FindElement(By.ClassName("aicon"));
            loginTanBtn.Click();

            webDriverWait.Until(x => webDriver.FindElement(By.CssSelector(".action.open")));

            var expandUserPanel = webDriver.FindElement(By.CssSelector(".action.open"));
            expandUserPanel.Click();

            webDriverWait.Until(x => webDriver.FindElement(By.ClassName("company")));

            var companyHeaderElements = webDriver.FindElements(By.ClassName("company"));


            Assert.That(companyHeaderElements.Select(x => x.Text), Has.Exactly(1).EqualTo("99999999-005"));
        }

        [TearDown]
        public void TearDown()
        {
            webDriver.Quit();
        }
    }
}