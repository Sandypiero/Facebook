using System;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using TechTalk.SpecFlow;

namespace TestProject1
{
    [Binding]
    public class FacebookLogin
    {
        private IWebDriver _driver;
        private WebDriverWait _wait;

        public FacebookLogin()
        {
            _driver = new ChromeDriver();
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
        }

        [Given(@"I navigate to Facebook login")]
        public void NavigateFacebook()
        {
            _driver.Navigate().GoToUrl("https://platform.testlio.com/login#/");
            _wait.Until(driver => driver.FindElement(By.TagName("body")).Displayed);
        }

        [When(@"I enter email and password")]
        public void EnterEmailandPassword()
        {
            var username = WaitUntilVisible(By.CssSelector("input[placeholder='Email']"));
            var password = WaitUntilVisible(By.CssSelector("input[placeholder='Password']"));

            username.Clear();
            username.SendKeys("sandy.piero@zohomail.in");
            password.Clear();
            password.SendKeys("Sandytestlio1*");
        }

        [When(@"I click Sign in")]
        public void ClickSignIn()
        {
            var loginButton = WaitUntilClickable(By.CssSelector(".Button_button__1jlTj, .Button_button__1jlTj button"));
            TryClick(loginButton);
        }

        [Then(@"I should be navigated to dashboard")]
        public void NavigatedToDashboard()
        {
            var tasksText = WaitUntilVisible(By.Name("Tasks")).Text;
            Assert.That(tasksText, Does.Contain("The text matches"));
        }

        [AfterScenario]
        public void Cleanup()
        {
            try
            {
                _driver?.Quit();
            }
            catch
            {
                // ignore cleanup errors
            }
        }

        private IWebElement WaitUntilVisible(By locator)
        {
            return _wait.Until(driver =>
            {
                var element = driver.FindElement(locator);
                return element.Displayed && element.Enabled ? element : null;
            });
        }

        private IWebElement WaitUntilClickable(By locator)
        {
            return WaitUntilVisible(locator);
        }

        private void TryClick(IWebElement element)
        {
            try
            {
                element.Click();
            }
            catch (ElementClickInterceptedException)
            {
                ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", element);
            }
        }
    }
}







