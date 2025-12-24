using NUnit.Framework;
using OpenQA.Selenium;

namespace SeleniumLab_Variant3.Tests
{
    public class StatusCodesTests : BaseTest
    {
        [Test]
        public void StatusCodes_Open200_CheckMessage()
        {
            // 1) Переходим на страницу Status Codes
            driver.FindElement(By.LinkText("Status Codes")).Click();

            // 2) Переходим на код 200
            driver.FindElement(By.LinkText("200")).Click();

            // 3) Проверяем, что есть сообщение про статус 200
            Assert.IsTrue(driver.PageSource.Contains("This page returned a 200 status code"));
        }
    }
}
