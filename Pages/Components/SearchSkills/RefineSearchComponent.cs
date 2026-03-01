using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace Mars_Advanced_Nunit_Selenium_Automation.Pages.Components.SearchSkills
{
    public class RefineSearchComponent
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        private readonly By refineSearchTextbox = By.CssSelector("div.search-box input[placeholder='Search skills']");
        private readonly By refineSearchIcon = By.CssSelector("div.search-box i.search.icon");

        public RefineSearchComponent(IWebDriver driver, WebDriverWait wait)
        {
            this.driver = driver ?? throw new ArgumentNullException(nameof(driver));
            this.wait = wait ?? throw new ArgumentNullException(nameof(wait));
        }

        public void EnterRefineSearchKeyword(string keyword)
        {
            wait.Until(ExpectedConditions.ElementIsVisible(refineSearchTextbox));
            var box = driver.FindElement(refineSearchTextbox);
            box.Clear();
            box.SendKeys(keyword);
        }

        public void ClickRefineSearchIcon()
        {
            wait.Until(ExpectedConditions.ElementToBeClickable(refineSearchIcon));
            driver.FindElement(refineSearchIcon).Click();
        }
    }
}
