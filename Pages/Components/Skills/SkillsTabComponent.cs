using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Linq;

namespace Mars_Advanced_Nunit_Selenium_Automation.Pages.Components.Skills
{
    public class SkillsTabComponent
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        private readonly By SkillsTab = By.CssSelector("a[data-tab='second']");
        private readonly By TableAny = By.XPath("//table");

        public SkillsTabComponent(IWebDriver driver, WebDriverWait wait)
        {
            this.driver = driver ?? throw new ArgumentNullException(nameof(driver));
            this.wait = wait ?? throw new ArgumentNullException(nameof(wait));
        }

        public void GoToSkillsTab()
        {
            var tab = wait.Until(ExpectedConditions.ElementToBeClickable(SkillsTab));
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