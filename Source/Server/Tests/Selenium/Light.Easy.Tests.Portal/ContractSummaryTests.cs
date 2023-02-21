namespace Light.Easy.Tests.Portal
{
    using Light.Easy.Tests.Portal.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Options;
    using NUnit.Framework;
    using OpenQA.Selenium;
    using OpenQA.Selenium.Interactions;
    using OpenQA.Selenium.Support.UI;
    using System;
    using System.Linq;
    using System.Threading;

    [TestFixture, Order(2)]
    public class ContractSummaryTests : BaseChromeWebDriverTest
    {
        [Test, Order(1)]
        public void TariffSmart3SExists_Click()
        {
            this.WebDriverWait.Until(x => this.WebDriver.FindElement(By.Id("SM2L")));
            var smartM2lTariffBtn = this.WebDriver.FindElement(By.Id("SM2L"));
            Assert.That(smartM2lTariffBtn.Displayed, Is.True);

            smartM2lTariffBtn.Click();
        }

        [Test, Order(2)]
        public void Portirung_Click()
        {
            var buttons = this.WebDriver.FindElements(By.CssSelector("#activationBlock button"));
            IWebElement portirungButton = null;
            foreach (var btn in buttons)
            {
                if (btn.Text == "Portierung")
                {
                    portirungButton = btn;
                    break;
                }
            }

            Thread.Sleep(2_000);

            Assert.NotNull(portirungButton);

            Assert.IsTrue(portirungButton.Displayed);

            portirungButton.SendKeys(Keys.Down);
            Thread.Sleep(1_000);
            portirungButton.Click();
        }

        [Test, Order(3)]
        public void Msisdn_Fill()
        {
            var txtMsisdn = this.WebDriver.FindElement(By.Id("msisdn"));
            Assert.IsTrue(txtMsisdn.Displayed);
            txtMsisdn.SendKeys("491510102441");
        }

        [Test, Order(4)]
        public void SelectSubTarif_Click()
        {
            IWebElement btnTarifSmartS = null;

            var elements = this.WebDriver.FindElements(By.CssSelector(".thumb.thumb-tariff span.text"));
            foreach (var item in elements)
            {
                if (item.Text == "Smart S")
                {
                    btnTarifSmartS = item;
                    break;
                }
            }
            Assert.NotNull(btnTarifSmartS);
            btnTarifSmartS.Click();
        }

        [Test, Order(5)]
        public void SelectHardware_Click()
        {
            IWebElement btnBasisHardware = null;
            var elements = this.WebDriver.FindElements(By.CssSelector(".thumb-tariff.sub"));

            foreach (var item in elements)
            {
                if (item.FindElement(By.CssSelector("span"))?.Text == "Basistarif")
                {
                    btnBasisHardware = item;
                    break;
                }
            }

            IJavaScriptExecutor exec = (IJavaScriptExecutor)this.WebDriver;
            exec.ExecuteScript("window.scrollBy(0,300)");

            Assert.IsNotNull(btnBasisHardware);

            btnBasisHardware.Click();
        }

        [Test, Order(6)]
        public void GoToCustomerDataBtn_Click()
        {
            var button = this.WebDriver.FindElement(By.Id("offerProceedBtn"));
            Assert.IsTrue(button.Displayed);

            Thread.Sleep(1_000);
            button.SendKeys(Keys.Down);
            Thread.Sleep(1_000);
            button.Click();
        }

        /// <summary>
        /// This is last test so we dispose all resources.
        /// </summary>
        [OneTimeTearDown]
        public void TearDown()
        {
            //
            // Program.Dispose();
        }
    }
}
