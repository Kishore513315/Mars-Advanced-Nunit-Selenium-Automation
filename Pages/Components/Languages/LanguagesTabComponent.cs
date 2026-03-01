using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace Mars_Advanced_Nunit_Selenium_Automation.Pages.Components.Languages
{
    public class LanguagesTabComponent
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        private readonly By LanguagesTab = By.CssSelector("a[data-tab='first']");
        private readonly By TableAny = By.XPath("//table");

        public LanguagesTabComponent(IWebDriver driver, WebDriverWait wait)
        {
            this.driver = driver ?? throw new ArgumentNullException(nameof(driver));
            this.wait = wait ?? throw new ArgumentNullException(nameof(wait));
        }

        public void GoToLanguagesTab()
        {
            var tab = wait.Until(ExpectedConditions.ElementToBeClickable(LanguagesTab));
            SafeClick(tab);
            wait.Until(ExpectedConditions.ElementExists(TableAny));
        }

        private void SafeClick(IWebElement element)
        {
            try { element.Click(); }
            catch { ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element); }
        }
    }
}
