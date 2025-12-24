using NUnit.Framework;
using OpenQA.Selenium;

namespace SeleniumLab_Variant3.Tests
{
    public class InputsTests : BaseTest
    {
        [Test]
        public void Inputs_EnterNumber_CheckValue()
        {
            // 1) Переходим на страницу Inputs
            driver.FindElement(By.LinkText("Inputs")).Click();

            // 2) Находим поле ввода
            var input = driver.FindElement(By.TagName("input"));

            // 3) Вводим число
            input.SendKeys("123");

            // 4) Проверяем значение
            Assert.AreEqual("123", input.GetAttribute("value"));
        }
    }
}
