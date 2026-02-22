using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace Mars_Advanced_Nunit_Selenium_Automation.Pages
{
    public class SearchSkillPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        public SearchSkillPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }


        private By postLoginReady = By.XPath("//div[contains(@class,'ui')][.//*[contains(normalize-space(),'Hi Kishore')]]");

        private By searchTextbox = By.XPath("/html/body/div[1]/div/div[1]/div[1]/input");

        private By searchIcon = By.XPath("/html/body/div[1]/div/div[1]/div[1]/i");

        private By noResultsMessage = By.XPath("//h3[contains(normalize-space(),'No results found')]");

        private By refineSearchTextbox = By.CssSelector("div.search-box input[placeholder='Search skills']");

        private By refineSearchIcon = By.CssSelector("div.search-box i.search.icon");

        private By allCategories = By.XPath("/html/body/div/div/div/div[2]/div/section/div/div[1]/div[1]/div/a[1]/b");

        private By testAutomationCategory = By.XPath("//a[contains(@class,'category')][contains(.,'Test Automation')]");

        private By resultCards = By.CssSelector("div.ui.card");

        private By seleniumSubCategory = By.XPath("//b[normalize-space()='Selenium']");

        private By apiTestingSubCategory = By.XPath("//a[contains(@class,'category')][contains(.,'API Testing')]");

        private By onlineFilter = By.XPath("/html/body/div/div/div/div[2]/div/section/div/div[1]/div[5]/button[1]");

        private By onsiteFilter = By.XPath("/html/body/div/div/div/div[2]/div/section/div/div[1]/div[5]/button[2]");

        private By showAllFilter = By.XPath("/html/body/div/div/div/div[2]/div/section/div/div[1]/div[5]/button[3]");

        private By resultCard = By.XPath("/html/body/div/div/div/div[2]/div/section/div/div[2]/div/div[2]/div/div/div/div[1]");

        private By skillText = By.XPath("/html/body/div/div/div/div[2]/div/section/div/div[2]/div/div[2]/div/div/div/div[2]");


        public void EnterSearchKeyword(string keyword)
        {
            wait.Until(ExpectedConditions.ElementIsVisible(searchTextbox));
            driver.FindElement(searchTextbox).Clear();
            driver.FindElement(searchTextbox).SendKeys(keyword);
        }

        public void ClickSearchIcon()
        {
            wait.Until(ExpectedConditions.ElementToBeClickable(searchIcon));
            driver.FindElement(searchIcon).Click();
        }

        public string GetNoResultsMessage()
        {
            wait.Until(ExpectedConditions.ElementIsVisible(noResultsMessage));
            return driver.FindElement(noResultsMessage).Text;
        }

        public void WaitForAnyResultCard()
        {
            wait.Until(d => d.FindElements(By.CssSelector("div.ui.card")).Count > 0);
        }

        public void GoToSearchResultsPage()
        {
            var longWait = new WebDriverWait(driver, TimeSpan.FromSeconds(25));
            longWait.Until(ExpectedConditions.ElementIsVisible(postLoginReady));

            wait.Until(ExpectedConditions.ElementIsVisible(searchTextbox));
            driver.FindElement(searchTextbox).Clear();

            wait.Until(ExpectedConditions.ElementToBeClickable(searchIcon));
            driver.FindElement(searchIcon).Click();

            wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//h3[normalize-space()='Refine Results']")));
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

        public void ClickAllCategories()
        {
            wait.Until(ExpectedConditions.ElementToBeClickable(allCategories));
            driver.FindElement(allCategories).Click();
        }

        public void ClickTestAutomation()
        {
            wait.Until(ExpectedConditions.ElementToBeClickable(testAutomationCategory));
            driver.FindElement(testAutomationCategory).Click();
        }

        public void ClickSeleniumSubCategory()
        {
            wait.Until(ExpectedConditions.ElementToBeClickable(seleniumSubCategory));
            driver.FindElement(seleniumSubCategory).Click();
        }

        public void ClickApiTestingSubCategory()
        {
            wait.Until(ExpectedConditions.ElementToBeClickable(apiTestingSubCategory));
            driver.FindElement(apiTestingSubCategory).Click();
        }

        public void ClickOnlineFilter()
        {
            wait.Until(ExpectedConditions.ElementToBeClickable(onlineFilter));
            driver.FindElement(onlineFilter).Click();
        }

        public void ClickOnsiteFilter()
        {
            wait.Until(ExpectedConditions.ElementToBeClickable(onsiteFilter));
            driver.FindElement(onsiteFilter).Click();
        }

        public void ClickShowAllFilter()
        {
            wait.Until(ExpectedConditions.ElementToBeClickable(showAllFilter));
            driver.FindElement(showAllFilter).Click();
        }

        public bool HasAnyResultCard()
        {
            return driver.FindElements(resultCards).Count > 0;
        }

        public string GetSkillText()
        {
            wait.Until(ExpectedConditions.ElementIsVisible(skillText));
            return driver.FindElement(skillText).Text;
        }
    }
}