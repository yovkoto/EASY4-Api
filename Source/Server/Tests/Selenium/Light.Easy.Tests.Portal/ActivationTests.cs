namespace Light.Easy.Tests.Portal
{
    using NUnit.Framework;

    [TestFixture, Order(3)]
    internal class ActivationTests : BaseChromeWebDriverTest
    {
        [Test, Order(1)]
        public void JustTest()
        {
            Assert.IsTrue(true);
        }

        /// <summary>
        /// This is last test so we dispose all resources.
        /// </summary>
        [OneTimeTearDown]
        public void TearDown()
        {
            Program.Dispose();
        }
    }
}
