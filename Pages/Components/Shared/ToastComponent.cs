using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace Mars_Advanced_Nunit_Selenium_Automation.Pages.Components.Shared
{
    public class ToastComponent
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        private readonly By ToastMessage = By.CssSelector(".ns-box-inner");

        public ToastComponent(IWebDriver driver, WebDriverWait wait)
        {
            this.driver = driver ?? throw new ArgumentNullException(nameof(driver));
            this.wait = wait ?? throw new ArgumentNullException(nameof(wait));
        }

        public string GetToastMessage()
        {
            return wait.Until(ExpectedConditions.ElementIsVisible(ToastMessage)).Text.Trim();
        }
    }
}