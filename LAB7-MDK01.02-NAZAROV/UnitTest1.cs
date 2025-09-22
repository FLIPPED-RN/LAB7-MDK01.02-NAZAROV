using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace LAB7_MDK01._02_NAZAROV
{
    public class KassirTests
    {
        private IWebDriver _driver;

        [SetUp]
        public void Setup()
        {
            _driver = new ChromeDriver();
            _driver.Manage().Window.Maximize();
            _driver.Navigate().GoToUrl("https://kgd.kassir.ru/");
        }

        [Test]
        public void Test_PageTitle()
        {
            Assert.That(_driver.Title, Is.EqualTo("АФИША КАЛИНИНГРАДА"));
        }

        [Test]
        public void Test_VisibleElements()
        {
            var logo = _driver.FindElement(By.CssSelector("img[alt='Логотип Kassir.ru']"));
            Assert.That(logo.Displayed, Is.True);
        }

        [Test]
        public void Test_NavigateToConcerts()
        {
            _driver.FindElement(By.LinkText("Концерт")).Click();
            Assert.That(_driver.Title, Does.Contain("Концерт"));
        }

        [Test]
        public void Test_SearchInput()
        {
            var searchBox = _driver.FindElement(By.CssSelector("input[type='search']"));
            searchBox.SendKeys("Дима Билан");
            Assert.That(searchBox.GetAttribute("value"), Is.EqualTo("Дима Билан"));
        }

        [Test]
        public void Test_SearchButton()
        {
            var searchBox = _driver.FindElement(By.CssSelector("input[type='search']"));
            searchBox.SendKeys("Дима Билан");
            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();
            Assert.That(_driver.Url, Does.Contain("search"));
        }

        [TearDown]
        public void TearDown()
        {
            if (_driver != null)
            {
                try
                {
                    _driver.Quit();
                }
                finally
                {
                    _driver.Dispose();
                }
            }
        }
    }
}