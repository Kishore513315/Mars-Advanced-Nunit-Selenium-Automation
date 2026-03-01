using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace Mars_Advanced_Nunit_Selenium_Automation.Pages.Components.SearchSkills
{
    public class SearchResultsComponent
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        private readonly By noResultsMessage = By.XPath("//h3[contains(normalize-space(),'No results found')]");
        private readonly By resultCards = By.CssSelector("div.ui.card");
        private readonly By skillText = By.XPath("/html/body/div/div/div/div[2]/div/section/div/div[2]/div/div[2]/div/div/div/div[2]");

        public SearchResultsComponent(IWebDriver driver, WebDriverWait wait)
        {
            this.driver = driver ?? throw new ArgumentNullException(nameof(driver));
            this.wait = wait ?? throw new ArgumentNullException(nameof(wait));
        }

        public void WaitForAnyResultCard()
        {
            wait.Until(d => d.FindElements(resultCards).Count > 0);
        }

        public bool HasAnyResultCard()
        {
            return driver.FindElements(resultCards).Count > 0;
        }

        public string GetNoResultsMessage()
        {
            wait.Until(ExpectedConditions.ElementIsVisible(noResultsMessage));
            return driver.FindElement(noResultsMessage).Text;
        }

        public string GetSkillText()
        {
            wait.Until(ExpectedConditions.ElementIsVisible(skillText));
            return driver.FindElement(skillText).Text;
        }
    }
}