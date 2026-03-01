using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using Mars_Advanced_Nunit_Selenium_Automation.Pages.Components.SearchSkills;
using System;

namespace Mars_Advanced_Nunit_Selenium_Automation.Pages
{
    public class SearchSkillPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        private readonly SearchHeaderComponent headerSearch;
        private readonly RefineSearchComponent refineSearch;
        private readonly CategoryFilterComponent categories;
        private readonly DeliveryFilterComponent deliveryFilters;
        private readonly SearchResultsComponent results;

        private readonly By postLoginReady = By.XPath("//div[contains(@class,'ui')][.//*[contains(normalize-space(),'Hi Kishore')]]");
        private readonly By refineResultsTitle = By.XPath("//h3[normalize-space()='Refine Results']");

        public SearchSkillPage(IWebDriver driver)
        {
            this.driver = driver ?? throw new ArgumentNullException(nameof(driver));
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            headerSearch = new SearchHeaderComponent(driver, wait);
            refineSearch = new RefineSearchComponent(driver, wait);
            categories = new CategoryFilterComponent(driver, wait);
            deliveryFilters = new DeliveryFilterComponent(driver, wait);
            results = new SearchResultsComponent(driver, wait);
        }

        public void EnterSearchKeyword(string keyword) => headerSearch.EnterSearchKeyword(keyword);
        public void ClickSearchIcon() => headerSearch.ClickSearchIcon();
        public string GetNoResultsMessage() => results.GetNoResultsMessage();
        public void WaitForAnyResultCard() => results.WaitForAnyResultCard();
        public bool HasAnyResultCard() => results.HasAnyResultCard();
        public void EnterRefineSearchKeyword(string keyword) => refineSearch.EnterRefineSearchKeyword(keyword);
        public void ClickRefineSearchIcon() => refineSearch.ClickRefineSearchIcon();
        public void ClickAllCategories() => categories.ClickAllCategories();
        public void ClickTestAutomation() => categories.ClickTestAutomation();
        public void ClickSeleniumSubCategory() => categories.ClickSeleniumSubCategory();
        public void ClickApiTestingSubCategory() => categories.ClickApiTestingSubCategory();
        public void ClickOnlineFilter() => deliveryFilters.ClickOnlineFilter();
        public void ClickOnsiteFilter() => deliveryFilters.ClickOnsiteFilter();
        public void ClickShowAllFilter() => deliveryFilters.ClickShowAllFilter();
        public string GetSkillText() => results.GetSkillText();

        public void GoToSearchResultsPage()
        {
            var longWait = new WebDriverWait(driver, TimeSpan.FromSeconds(25));
            longWait.Until(ExpectedConditions.ElementIsVisible(postLoginReady));

            headerSearch.ClearSearchBox();
            headerSearch.ClickSearchIcon();

            wait.Until(ExpectedConditions.ElementIsVisible(refineResultsTitle));
        }
    }
}