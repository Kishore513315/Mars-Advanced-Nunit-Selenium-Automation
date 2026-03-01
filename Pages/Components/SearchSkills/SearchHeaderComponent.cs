using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace Mars_Advanced_Nunit_Selenium_Automation.Pages.Components.SearchSkills
{
    public class SearchHeaderComponent
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        private readonly By searchTextbox = By.XPath("/html/body/div[1]/div/div[1]/div[1]/input");
        private readonly By searchIcon = By.XPath("/html/body/div[1]/div/div[1]/div[1]/i");

        public SearchHeaderComponent(IWebDriver driver, WebDriverWait wait)
        {
            this.driver = driver ?? throw new ArgumentNullException(nameof(driver));
            this.wait = wait ?? throw new ArgumentNullException(nameof(wait));
        }

        public void EnterSearchKeyword(string keyword)
        {
            wait.Until(ExpectedConditions.ElementIsVisible(searchTextbox));
            var el = driver.FindElement(searchTextbox);
            el.Clear();
            el.SendKeys(keyword);
        }

        public void ClickSearchIcon()
        {
            wait.Until(ExpectedConditions.ElementToBeClickable(searchIcon));
            driver.FindElement(searchIcon).Click();
        }

        public void ClearSearchBox()
        {
            wait.Until(ExpectedConditions.ElementIsVisible(searchTextbox));
            driver.FindElement(searchTextbox).Clear();
        }
    }
}