using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Light.Easy.Tests.Osf
{
    [TestClass]
    public class SimpleTests
    {
        [TestMethod]
        public void TestMethod1()
        {
            double expected = 2.5;
            double actual = 2.5;
            Assert.AreEqual(expected, actual, 0.001, "Account not debited correctly");
        }
    }
}
