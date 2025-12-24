using NUnit.Framework;
using OpenQA.Selenium;

namespace SeleniumLab_Variant3.Tests
{
    public class AddRemoveElementsTests : BaseTest
    {
        [Test]
        public void AddRemove_AddOneElement_ThenRemove()
        {
            // 1) Переходим на страницу Add/Remove Elements
            driver.FindElement(By.LinkText("Add/Remove Elements")).Click();

            // 2) Нажимаем "Add Element"
            driver.FindElement(By.XPath("//button[text()='Add Element']")).Click();

            // 3) Проверяем, что появилась кнопка Delete
            var deleteButton = driver.FindElement(By.CssSelector("button.added-manually"));
            Assert.IsTrue(deleteButton.Displayed);

            // 4) Нажимаем Delete
            deleteButton.Click();

            // 5) Проверяем, что кнопок Delete больше нет
            var deleteButtons = driver.FindElements(By.CssSelector("button.added-manually"));
            Assert.AreEqual(0, deleteButtons.Count);
        }
    }
}
