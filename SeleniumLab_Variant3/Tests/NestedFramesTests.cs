using NUnit.Framework;
using OpenQA.Selenium;

namespace SeleniumLab_Variant3.Tests
{
    public class NestedFramesTests : BaseTest
    {
        [Test]
        public void NestedFrames_OpenLeftFrame_CheckText()
        {
            // 1) Переходимо на сторінку Nested Frames
            driver.FindElement(By.LinkText("Nested Frames")).Click();

            // 2) Переходимо у верхній фрейм
            driver.SwitchTo().Frame("frame-top");

            // 3) Переходимо у лівий фрейм
            driver.SwitchTo().Frame("frame-left");

            // 4) Перевіряємо текст у фреймі
            Assert.IsTrue(driver.PageSource.Contains("LEFT"));

            // 5) Повертаємось до основного контенту
            driver.SwitchTo().DefaultContent();
        }
    }
}
