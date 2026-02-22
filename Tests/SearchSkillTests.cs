using Mars_Advanced_Nunit_Selenium_Automation.Models;
using Mars_Advanced_Nunit_Selenium_Automation.Pages;
using Mars_Advanced_Nunit_Selenium_Automation.Utilities;
using NUnit.Framework;

namespace Mars_Advanced_Nunit_Selenium_Automation.Tests
{
    public class SearchSkillTests : BaseTest
    {
        private SearchSkillPage searchSkillPage = null!;

        [SetUp]
        public void SetupSearchSkill()
        {
            searchSkillPage = new SearchSkillPage(driver);
           // searchSkillPage.GoToSearchResultsPage();
        }

        [Test]
        public void TC_SS_001_Search_Exact_Keyword()
        {
            var data = JsonReader.ReadJson<SearchSkillTestCaseData>(
                @"TestData\SearchSkillJSON\TC_SS_001.json");

            searchSkillPage.EnterSearchKeyword(data.Keyword!);
            searchSkillPage.ClickSearchIcon();

            bool hasResults = searchSkillPage.HasAnyResultCard();

            if (!hasResults)
            {
                string actualMessage = searchSkillPage.GetNoResultsMessage();

                Assert.Fail(
                    $"Expected '{data.ExpectedResult}' but got '{actualMessage}'");
            }

            Assert.Pass();
        }

        [Test]
        public void TC_SS_002_Search_Selenium()
        {
            var data = JsonReader.ReadJson<SearchSkillTestCaseData>(
                @"TestData\SearchSkillJSON\TC_SS_002.json");

            searchSkillPage.EnterSearchKeyword(data.Keyword!);
            searchSkillPage.ClickSearchIcon();

            bool hasResults = searchSkillPage.HasAnyResultCard();

            if (!hasResults)
            {
                string actualMessage = searchSkillPage.GetNoResultsMessage();

                Assert.Fail(
                    $"Expected '{data.ExpectedResult}' but got '{actualMessage}'");
            }

            Assert.Pass();
        }

        [Test]
        public void TC_SS_005_Invalid_Search()
        {
            var data = JsonReader.ReadJson<SearchSkillTestCaseData>(@"TestData\SearchSkillJSON\TC_SS_005.json");

            // open search results page
            searchSkillPage.ClickSearchIcon();

            // use refine panel search (left side)
            searchSkillPage.EnterRefineSearchKeyword(data.Keyword!);
            searchSkillPage.ClickRefineSearchIcon();

            string actualMessage = searchSkillPage.GetNoResultsMessage();
            Assert.That(actualMessage, Is.EqualTo(data.ExpectedMessage));
        }

        [Test]
        public void TC_SS_006_Filter_Online()
        {
            searchSkillPage.ClickSearchIcon();
         searchSkillPage.ClickAllCategories();
            searchSkillPage.ClickTestAutomation();
            searchSkillPage.ClickApiTestingSubCategory();
            searchSkillPage.ClickOnlineFilter();

            searchSkillPage.WaitForAnyResultCard();
            Assert.That(searchSkillPage.HasAnyResultCard(), Is.True);
        }

        [Test]
        public void TC_SS_007_TestAutomation_Category()
        {
            searchSkillPage.ClickSearchIcon();
          searchSkillPage.ClickAllCategories();
            searchSkillPage.ClickTestAutomation();

            searchSkillPage.WaitForAnyResultCard();
            Assert.That(searchSkillPage.HasAnyResultCard(), Is.True);
        }
    }
}
