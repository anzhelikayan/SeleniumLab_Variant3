using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

namespace SeleniumLab_Variant3.Tests
{
    public class HoversTests : BaseTest
    {
        [Test]
        public void Hovers_HoverFirstImage_CheckUser1Visible()
        {
            // 1) Открываем страницу Hovers
            driver.FindElement(By.LinkText("Hovers")).Click();

            // 2) Находим первую карточку с картинкой
            var firstFigure = driver.FindElement(By.CssSelector(".figure"));

            // 3) Наводим мышку (hover)
            new Actions(driver).MoveToElement(firstFigure).Perform();

            // 4) Проверяем, что появился текст "name: user1"
            var caption = firstFigure.FindElement(By.CssSelector(".figcaption"));
            Assert.IsTrue(caption.Text.Contains("name: user1"), "После hover не появился текст 'name: user1'.");
        }
    }
}
