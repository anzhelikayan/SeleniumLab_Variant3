using NUnit.Framework;
using OpenQA.Selenium;

namespace SeleniumLab_Variant3.Tests
{
    public class CheckboxesTests : BaseTest
    {
        [Test]
        public void Checkboxes_SelectFirstCheckbox()
        {
            // 1. Переходим на страницу Checkboxes
            driver.FindElement(By.LinkText("Checkboxes")).Click();

            // 2. Находим все чекбоксы
            var checkboxes = driver.FindElements(By.CssSelector("input[type='checkbox']"));

            // 3. Проверяем, что их два
            Assert.AreEqual(2, checkboxes.Count);

            // 4. Кликаем по первому чекбоксу
            checkboxes[0].Click();

            // 5. Проверяем, что он стал отмеченным
            Assert.IsTrue(checkboxes[0].Selected);
        }
    }
}
