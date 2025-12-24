using NUnit.Framework;

namespace SeleniumLab_Variant3.Tests
{
    public class SmokeTests : BaseTest
    {
        [Test]
        public void OpenHomePageTest()
        {
            Assert.IsTrue(driver.Title.Contains("The Internet"));
        }
    }
}
