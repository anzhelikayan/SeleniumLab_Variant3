using NUnit.Framework;
using OpenQA.Selenium;

namespace SeleniumLab_Variant3.Tests
{
    public class FormAuthenticationTests : BaseTest
    {
        [Test]
        public void FormAuthentication_ValidLogin_CheckSuccessMessage()
        {
            // 1) Переходимо на сторінку Form Authentication
            driver.FindElement(By.LinkText("Form Authentication")).Click();

            // 2) Вводимо логін
            driver.FindElement(By.Id("username")).SendKeys("tomsmith");

            // 3) Вводимо пароль
            driver.FindElement(By.Id("password")).SendKeys("SuperSecretPassword!");

            // 4) Натискаємо Login
            driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            // 5) Перевіряємо повідомлення про успішний вхід
            Assert.IsTrue(driver.PageSource.Contains("You logged into a secure area"));
        }
    }
}
