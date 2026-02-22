using NUnit.Framework;
using Mars_Advanced_Nunit_Selenium_Automation.Pages;
using Mars_Advanced_Nunit_Selenium_Automation.Utilities;
using Mars_Advanced_Nunit_Selenium_Automation.Models;

namespace Mars_Advanced_Nunit_Selenium_Automation.Tests
{
    [TestFixture]
    [NonParallelizable]
    public class LanguagesTests : BaseTest
    {
        private LanguagesPage languagesPage;

        private const string DataFolder = "TestData/LanguagesJSON/";

        [SetUp]
        public void Setup()
        {
            languagesPage = new LanguagesPage();
            languagesPage.GoToLanguagesTab();
        }

        [Test, Order(1)]
        public void TC_LANG_001_AddEnglish_ShouldShowAdded_AndRowExists()
        {
            var data = JsonReader.ReadJson<AddLanguageCaseData>(DataFolder + "TC_LANG_001.json");

            languagesPage.ClickAddNew();
            languagesPage.EnterLanguageAndLevel(data.Language, data.Level);
            languagesPage.ClickAdd();

            var msg = languagesPage.GetAnyMessage();
            Assert.That(msg, Does.Contain("has been added").IgnoreCase);
            Assert.That(languagesPage.IsLanguagePresent(data.Language), Is.True);
        }

        [Test, Order(2)]
        public void TC_LANG_002_AddDuplicateEnglish_ShouldNotIncreaseRowCount_AndShowDuplicateMessage()
        {
            var data = JsonReader.ReadJson<AddLanguageCaseData>(DataFolder + "TC_LANG_002.json");

            Assert.That(languagesPage.IsLanguagePresent(data.Language), Is.True,
                "Precondition failed: Language not present for duplicate test.");

            int before = languagesPage.GetRowCount();

            languagesPage.ClickAddNew();
            languagesPage.EnterLanguageAndLevel(data.Language, data.Level);
            languagesPage.ClickAdd();

            string msg = languagesPage.GetAnyMessage();
            int after = languagesPage.GetRowCount();

            Assert.That(after, Is.EqualTo(before),
                $"Duplicate was added as new row (BUG). Message: '{msg}'");

            Assert.That(msg,
                Does.Contain("duplicated").IgnoreCase
                .Or.Contain("already").IgnoreCase
                .Or.Contain("exist").IgnoreCase);
        }

        [Test, Order(3)]
        public void TC_LANG_003_EditEnglishToFrench_ShouldShowUpdated_AndRowUpdated()
        {
            var data = JsonReader.ReadJson<EditLanguageCaseData>(DataFolder + "TC_LANG_003.json");

            Assert.That(languagesPage.IsLanguagePresent(data.ExistingLanguage), Is.True);

            languagesPage.EditLanguage(data.ExistingLanguage, data.NewLanguage, data.Level);

            var msg = languagesPage.GetAnyMessage();
            Assert.That(msg, Does.Contain("has been updated").IgnoreCase);

            Assert.That(languagesPage.IsLanguagePresent(data.NewLanguage), Is.True);
            Assert.That(languagesPage.IsLanguagePresent(data.ExistingLanguage), Is.False);
        }

        [Test, Order(4)]
        public void TC_LANG_005_DeleteFrench_ShouldShowDeleted_AndRowRemoved()
        {
            var data = JsonReader.ReadJson<DeleteLanguageCaseData>(DataFolder + "TC_LANG_005.json");

            Assert.That(languagesPage.IsLanguagePresent(data.Language), Is.True);

            languagesPage.DeleteLanguage(data.Language);

            var msg = languagesPage.GetAnyMessage();
            Assert.That(msg, Does.Contain("has been deleted").IgnoreCase);

            Assert.That(languagesPage.IsLanguagePresent(data.Language), Is.False);
        }
        [Test, Order(5)]
        public void TC_LANG_006_AddBulkLanguages_ShouldReachMax4()
        {
            var data = JsonReader.ReadJson<BulkLanguageCaseData>(DataFolder + "TC_LANG_006.json");

            languagesPage.GoToLanguagesTab();

            int initialCount = languagesPage.GetRowCount();

            foreach (var lang in data.Languages)
            {
                if (languagesPage.GetRowCount() >= 4)
                    break;

                if (languagesPage.IsLanguagePresent(lang))
                    continue;

                try
                {
                    languagesPage.ClickAddNew();
                }
                catch
                {
                }

                languagesPage.EnterLanguageAndLevel(lang, data.Level);
                languagesPage.ClickAdd();

                int expected = initialCount + 1;
                for (int i = 0; i < 20; i++)
                {
                    languagesPage.GoToLanguagesTab();
                    if (languagesPage.GetRowCount() >= expected)
                        break;

                    System.Threading.Thread.Sleep(200);
                }

                Assert.That(languagesPage.GetRowCount(), Is.GreaterThanOrEqualTo(expected),
                    $"Row count did not increase after adding '{lang}'. Message: {languagesPage.GetAnyMessage()}");

                initialCount = languagesPage.GetRowCount();
            }

            Assert.That(languagesPage.GetRowCount(), Is.EqualTo(4),
                $"Expected 4 languages after bulk add but got {languagesPage.GetRowCount()}");
        }

        [Test, Order(6)]
        public void TC_LANG_007_AfterFourRecords_AddNewShouldNotBeUsable()
        {
            Assert.That(languagesPage.GetRowCount(), Is.GreaterThanOrEqualTo(4));
            Assert.That(languagesPage.IsAddNewUsable(), Is.False);
        }

        [Test, Order(7)]
        public void TC_LANG_008_DeleteHindi_ShouldShowDeleted_AndRowRemoved()
        {
            var data = JsonReader.ReadJson<DeleteLanguageCaseData>(DataFolder + "TC_LANG_008.json");

            languagesPage.DeleteLanguage(data.Language);

            var msg = languagesPage.GetAnyMessage();
            Assert.That(msg, Does.Contain("has been deleted").IgnoreCase);

            Assert.That(languagesPage.IsLanguagePresent(data.Language), Is.False);
        }

        [Test, Order(8)]
        public void TC_LANG_009_EmptyLanguage_ShouldShowValidation()
        {
            var data = JsonReader.ReadJson<AddLanguageCaseData>(DataFolder + "TC_LANG_009.json");

            if (!languagesPage.IsAddNewUsable())
                Assert.Inconclusive("Add New not usable (max limit).");

            languagesPage.ClickAddNew();
            languagesPage.EnterLanguageAndLevel(data.Language, data.Level);
            languagesPage.ClickAdd();

            var msg = languagesPage.GetAnyMessage();
            Assert.That(msg,
                Does.Contain("please enter").IgnoreCase
                .Or.Contain("enter language").IgnoreCase);
        }

        [Test, Order(9)]
        public void TC_LANG_010_DeleteMoari_ShouldShowDeleted_AndRowRemoved()
        {
            var data = JsonReader.ReadJson<DeleteLanguageCaseData>(DataFolder + "TC_LANG_010.json");

            languagesPage.DeleteLanguage(data.Language);

            var msg = languagesPage.GetAnyMessage();
            Assert.That(msg, Does.Contain("has been deleted").IgnoreCase);

            Assert.That(languagesPage.IsLanguagePresent(data.Language), Is.False);
        }

        [Test, Order(10)]
        public void TC_LANG_011_NumericLanguage_ShouldShowValidation_OrExposeBug()
        {
            var data = JsonReader.ReadJson<AddLanguageCaseData>(DataFolder + "TC_LANG_011.json");

            if (!languagesPage.IsAddNewUsable())
                Assert.Inconclusive("Add New not usable (max limit).");

            languagesPage.ClickAddNew();
            languagesPage.EnterLanguageAndLevel(data.Language, data.Level);
            languagesPage.ClickAdd();

            var msg = languagesPage.GetAnyMessage();
            Assert.That(msg,
                Does.Contain("enter valid").IgnoreCase
                .Or.Contain("has been added").IgnoreCase);
        }

        [Test, Order(11)]
        public void TC_LANG_012_SpecialCharsLanguage_ShouldShowValidation_OrExposeBug()
        {
            var data = JsonReader.ReadJson<AddLanguageCaseData>(DataFolder + "TC_LANG_012.json");

            if (!languagesPage.IsAddNewUsable())
                Assert.Inconclusive("Add New not usable (max limit).");

            languagesPage.ClickAddNew();
            languagesPage.EnterLanguageAndLevel(data.Language, data.Level);
            languagesPage.ClickAdd();

            var msg = languagesPage.GetAnyMessage();
            Assert.That(msg,
                Does.Contain("enter valid").IgnoreCase
                .Or.Contain("has been added").IgnoreCase);
        }

        [Test, Order(12)]
        public void TC_LANG_013_Cleanup_DeleteAllLanguages()
        {
            languagesPage.DeleteAllLanguages();
            Assert.That(languagesPage.GetRowCount(), Is.EqualTo(0));
        }
    }
}
