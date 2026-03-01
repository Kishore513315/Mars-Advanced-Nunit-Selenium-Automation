using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace Mars_Advanced_Nunit_Selenium_Automation.Pages.Components.Shared
{
    public class HeaderComponent
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        private readonly By SignInBtn = By.XPath("//a[contains(text(),'Sign In')]");
        private readonly By UserGreeting = By.XPath("//span[contains(@class,'dropdown link') and contains(normalize-space(.),'Hi')]");

        public HeaderComponent(IWebDriver driver, WebDriverWait wait)
        {
            this.driver = driver ?? throw new ArgumentNullException(nameof(driver));
            this.wait = wait ?? throw new ArgumentNullException(nameof(wait));
        }

        public void ClickSignIn()
        {
            wait.Until(ExpectedConditions.ElementToBeClickable(SignInBtn)).Click();
        }

        public string GetGreetingText()
        {
            var el = wait.Until(ExpectedConditions.ElementIsVisible(UserGreeting));
            return el.Text.Trim();
        }

        public bool IsGreetingVisible()
        {
            try
            {
                wait.Until(ExpectedConditions.ElementIsVisible(UserGreeting));
                return true;
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }
    }
}