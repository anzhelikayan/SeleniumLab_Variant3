using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SeleniumLab_Variant3.Tests
{
    public class DropdownTests : BaseTest
    {
        [Test]
        public void Dropdown_SelectOption1_CheckSelectedText()
        {
            // 1) Переходим на страницу Dropdown
            driver.FindElement(By.LinkText("Dropdown")).Click();

            // 2) Находим dropdown по Id и создаем SelectElement
            var select = new SelectElement(driver.FindElement(By.Id("dropdown")));

            // 3) Выбираем Option 1
            select.SelectByValue("1");

            // 4) Проверяем, что выбралась Option 1
            Assert.AreEqual("Option 1", select.SelectedOption.Text);
        }
    }
}
