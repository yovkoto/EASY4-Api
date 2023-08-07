namespace Light.Easy.Tests.Portal
{
    using System;
    using System.Threading;
    using NUnit.Framework;
    using OpenQA.Selenium;
    using OpenQA.Selenium.Support.UI;

    [TestFixture]
    [Order(2)]
    internal class ContractSummaryTests : BaseChromeWebDriverTest
    {
        [Test]
        [Order(1)]
        public void TariffSmart3SExists_Click()
        {
            this.WebDriverWait.Until(x => this.WebDriver.FindElement(By.Id(this.Options.ContractSummaryTestOptions.BasisTarif)));
            var smartM2lTariffBtn = this.WebDriver.FindElement(By.Id(this.Options.ContractSummaryTestOptions.BasisTarif));
            Assert.That(smartM2lTariffBtn.Displayed, Is.True);

            smartM2lTariffBtn.Click();
        }

        [Test]
        [Order(2)]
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

        [Test]
        [Order(3)]
        public void Msisdn_Fill()
        {
            var txtMsisdn = this.WebDriver.FindElement(By.Id("msisdn"));
            Assert.IsTrue(txtMsisdn.Displayed);
            txtMsisdn.SendKeys(this.Options.ContractSummaryTestOptions.Msisdn);
        }

        [Test]
        [Order(4)]
        public void SelectSubTarif_Click()
        {
            IWebElement btnTarifSmartS = null;

            var elements = this.WebDriver.FindElements(By.CssSelector(".thumb.thumb-tariff span.text"));
            foreach (var item in elements)
            {
                if (item.Text == this.Options.ContractSummaryTestOptions.SubTarif)
                {
                    btnTarifSmartS = item;
                    break;
                }
            }

            Assert.NotNull(btnTarifSmartS);
            btnTarifSmartS.Click();
        }

        [Test]
        [Order(5)]
        public void SelectHardware_Click()
        {
            IWebElement btnBasisHardware = null;
            var elements = this.WebDriver.FindElements(By.CssSelector(".thumb-tariff.sub"));

            foreach (var item in elements)
            {
                if (item.FindElement(By.CssSelector("span"))?.Text == this.Options.ContractSummaryTestOptions.Hardware)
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

        [Test]
        [Order(6)]
        public void GoToCustomerDataBtn_Click()
        {
            var button = this.WebDriver.FindElement(By.Id("offerProceedBtn"));
            Assert.IsTrue(button.Displayed);

            Thread.Sleep(1_000);
            button.SendKeys(Keys.Down);
            Thread.Sleep(1_000);
            button.Click();
            Thread.Sleep(2_000);
        }

        [Test]
        [Order(7)]
        public void Input_Anrede()
        {
            var elementHerr = this.WebDriver.FindElement(By.XPath($"//*[@id='oeccustomer-{this.Options.ContractSummaryTestOptions.Sex}']/div[2]/label"));
            Assert.IsNotNull(elementHerr);
            elementHerr.Click();
        }

        [Test]
        [Order(8)]
        public void Input_Firstname()
        {
            var txtFirstname = this.WebDriver.FindElement(By.Name("firstname"));
            Assert.That(txtFirstname.Displayed, Is.True);
            txtFirstname.SendKeys(this.Options.ContractSummaryTestOptions.Firstname);
        }

        [Test]
        [Order(9)]
        public void Input_Lastname()
        {
            var txtLastname = this.WebDriver.FindElement(By.Name("surname"));
            Assert.That(txtLastname.Displayed, Is.True);
            txtLastname.SendKeys(this.Options.ContractSummaryTestOptions.Lastname);
        }

        [Test]
        [Order(10)]
        public void Input_BirthDate()
        {
            // TODO: pickers are wrong here (atleast the Year is good this why it works for us)
            DateTime birthDate = this.Options.ContractSummaryTestOptions.BirthDate;
            var dayPicker = this.WebDriver.FindElement(By.Name("birthdayDay"));
            dayPicker.SendKeys(birthDate.Day.ToString());

            var monthPicker = this.WebDriver.FindElement(By.Name("birthdayMonth"));
            monthPicker.SendKeys(birthDate.Month.ToString());

            var yearPicker = this.WebDriver.FindElement(By.Name("birthdayYear"));
            yearPicker.SendKeys(birthDate.Year.ToString());
        }

        [Test]
        [Order(11)]
        public void Input_Addr_Street()
        {
            var txtStreet = this.WebDriver.FindElement(By.Name("address.street"));
            Assert.That(txtStreet.Displayed, Is.True);
            txtStreet.SendKeys(this.Options.ContractSummaryTestOptions.Street);
        }

        [Test]
        [Order(12)]
        public void Input_Addr_StreetNr()
        {
            var txtStreetNr = this.WebDriver.FindElement(By.Name("address.nr"));
            Assert.That(txtStreetNr.Displayed, Is.True);
            txtStreetNr.SendKeys(this.Options.ContractSummaryTestOptions.StreetNr);
        }

        [Test]
        [Order(13)]
        public void Input_Addr_Zip()
        {
            var txtZip = this.WebDriver.FindElement(By.Name("address.zip"));
            Assert.That(txtZip.Displayed, Is.True);
            txtZip.SendKeys(this.Options.ContractSummaryTestOptions.Zip);
        }

        [Test]
        [Order(14)]
        public void Input_Addr_City()
        {
            var city = this.WebDriver.FindElement(By.Name("address.city"));
            Assert.That(city.Displayed, Is.True);
            city.SendKeys(this.Options.ContractSummaryTestOptions.City);
        }

        [Test]
        [Order(15)]
        public void Input_Email()
        {
            var email = this.WebDriver.FindElement(By.Name("email"));
            Assert.That(email.Displayed, Is.True);
            email.SendKeys(this.Options.ContractSummaryTestOptions.Email);
        }

        [Test]
        [Order(16)]
        public void Input_Email2()
        {
            var email2 = this.WebDriver.FindElement(By.Name("email2"));
            Assert.That(email2.Displayed, Is.True);
            email2.SendKeys(this.Options.ContractSummaryTestOptions.Email);
        }

        [Test]
        [Order(17)]
        public void Input_Password()
        {
            var password = this.WebDriver.FindElement(By.Name("password"));
            Assert.That(password.Displayed, Is.True);
            password.SendKeys(this.Options.ContractSummaryTestOptions.CustomerPassword);
        }

        [Test]
        [Order(18)]
        public void Select_MnpProvider()
        {
            var select = this.WebDriver.FindElement(By.Name("mnp.provider"));
            Assert.That(select.Displayed, Is.True);
            select.SendKeys("B"); // to pick the Blau.de
        }

        [Test]
        [Order(19)]
        public void Select_No_PreviousCustomerBusiness()
        {
            var label = this.WebDriver.FindElement(By.XPath("//*[@id=\"oecwasPreviousCustomerBusiness_1\"]/div/label"));

            IJavaScriptExecutor exec = (IJavaScriptExecutor)this.WebDriver;
            exec.ExecuteScript("window.scrollBy(0,300)");
            Thread.Sleep(1_000);

            // label.SendKeys(Keys.Down);
            Assert.That(label.Displayed, Is.True);
            label.Click();
        }

        [Test]
        [Order(20)]
        public void Input_CustomerNrMnp()
        {
            var customerNrMnp = this.WebDriver.FindElement(By.Name("mnp.customerNr"));
            Assert.That(customerNrMnp.Displayed, Is.True);
            customerNrMnp.SendKeys(this.Options.ContractSummaryTestOptions.CustomerNrMnp);
        }

        [Test]
        [Order(21)]
        public void Input_PersonLegitimationNumber()
        {
            var ligitimationId = this.WebDriver.FindElement(By.Name("legitimation.id"));
            Assert.That(ligitimationId.Displayed, Is.True);
            ligitimationId.SendKeys(this.Options.ContractSummaryTestOptions.PersonUniqueNumber);
        }

        [Test]
        [Order(22)]
        public void Input_PersonLegitimationAuthority()
        {
            var legitimationAuthority = this.WebDriver.FindElement(By.Name("legitimation.authority"));
            Assert.That(legitimationAuthority.Displayed, Is.True);
            legitimationAuthority.SendKeys(this.Options.ContractSummaryTestOptions.City);
        }

        [Test]
        [Order(23)]
        public void Input_Iban()
        {
            var iban = this.WebDriver.FindElement(By.Name("payment.iban"));
            Assert.That(iban.Displayed, Is.True);
            iban.SendKeys(this.Options.ContractSummaryTestOptions.Iban);
        }

        [Test]
        [Order(24)]
        public void Click_Btn_Next()
        {
            var button = this.WebDriver.FindElement(By.XPath("//*[@id='container-main']/div/div[1]/div[9]/div[2]/div[1]/div/div[2]/button"));
            Assert.IsTrue(button.Displayed);

            Thread.Sleep(500);
            button.SendKeys(Keys.Down);
            Thread.Sleep(500);
            button.Click();
        }

        [Test]
        [Order(25)]
        public void Click_Consent()
        {
            this.WebDriverWait.Until(x => this.WebDriver.FindElement(By.XPath("//*[@id=\"oecconsent_true\"]/div/label")));

            var button = this.WebDriver.FindElement(By.XPath("//*[@id=\"oecconsent_true\"]/div/label"));

            Assert.IsTrue(button.Displayed);

            button.Click();
        }

        [Test]
        [Order(26)]
        public void Click_ValidateContractData_Btn()
        {
            IJavaScriptExecutor exec = (IJavaScriptExecutor)this.WebDriver;
            exec.ExecuteScript("window.scrollBy(0,300)");

            var button = this.WebDriver.FindElement(By.Id("buttonRequestContract"));
            button.Click();
        }

        [Test]
        [Order(27)]
        public void Click_Print()
        {
            var waitDriver = new WebDriverWait(this.WebDriver, TimeSpan.FromMinutes(2));
            waitDriver.Until(x => this.WebDriver.FindElement(By.XPath("/html/body/div/div/div[2]/div/div/div/div/div[4]/div[2]/button")));

            IJavaScriptExecutor exec = (IJavaScriptExecutor)this.WebDriver;
            exec.ExecuteScript("window.scrollBy(0,300)");

            var button = this.WebDriver.FindElement(By.XPath("/html/body/div/div/div[2]/div/div/div/div/div[4]/div[2]/button"));
            Assert.That(button.Displayed, Is.True);
            Assert.That(button.Enabled, Is.True);
            button.Click();
        }

        [Test]
        [Order(28)]
        public void Click_ContractSummaryBtn()
        {
            IJavaScriptExecutor exec = (IJavaScriptExecutor)this.WebDriver;
            exec.ExecuteScript("window.scrollBy(0,-400)");

            var waitDriver = new WebDriverWait(this.WebDriver, TimeSpan.FromMinutes(2));
            waitDriver.Until(x => this.WebDriver.FindElement(By.CssSelector(".aicon.contractSummaryButton")));

            var button = this.WebDriver.FindElement(By.CssSelector(".aicon.contractSummaryButton"));
            Assert.That(button.Displayed, Is.True);
            button.Click();
        }

        [Test]
        [Order(29)]
        public void Click_ContractSummaryBtnDownload()
        {
            var waitDriver = new WebDriverWait(this.WebDriver, TimeSpan.FromMinutes(2));
            waitDriver.Until(x => this.WebDriver.FindElement(By.CssSelector(".aicon.contractSummaryButton")));

            var button = this.WebDriver.FindElement(By.CssSelector(".aicon.contractSummaryButton"));
            Assert.That(button.Displayed, Is.True);
            button.Click();

            Thread.Sleep(2_000); // allow the CS pdf to be downloaded
        }
    }
}
