using NUnit.Framework;
using OpenQA.Selenium;

namespace SeleniumLab_Variant3.Tests
{
    public class DisappearingElementsTests : BaseTest
    {
        [Test]
        public void DisappearingElements_Open_CheckMenuItemsExist()
        {
            // 1) Открываем страницу Disappearing Elements
            driver.FindElement(By.LinkText("Disappearing Elements")).Click();

            // 2) Проверяем, что меню есть и в нем минимум 4 пункта
            var menuItems = driver.FindElements(By.CssSelector("ul li"));
            Assert.IsTrue(menuItems.Count >= 4, "Ожидалось минимум 4 пункта меню.");

            // 3) Проверяем, что пункты отображаются
            foreach (var item in menuItems)
            {
                Assert.IsTrue(item.Displayed);
            }
        }
    }
}
