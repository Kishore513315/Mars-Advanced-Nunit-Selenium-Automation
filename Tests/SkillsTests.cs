using NUnit.Framework;
using Mars_Advanced_Nunit_Selenium_Automation.Pages;
using Mars_Advanced_Nunit_Selenium_Automation.Utilities;
using Mars_Advanced_Nunit_Selenium_Automation.Models;

namespace Mars_Advanced_Nunit_Selenium_Automation.Tests
{
    [TestFixture]
    [NonParallelizable]
    public class SkillsTests : BaseTest
    {
        private SkillsPage skillsPage;
        private const string DataFolder = "TestData/SkillsJSON/";

        [SetUp]
        public void Setup()
        {
            skillsPage = new SkillsPage();
            skillsPage.GoToSkillsTab();
        }

        [Test, Order(1)]
        public void TC_SKILL_001_AddSkill_ShouldShowAdded_AndRowExists()
        {
            var data = JsonReader.ReadJson<AddSkillCaseData>(DataFolder + "TC_SKILL_001.json");

            skillsPage.ClickAddNew();
            skillsPage.EnterSkillAndLevel(data.Skill, data.Level);
            skillsPage.ClickAdd();

            var msg = skillsPage.GetAnyMessage();
            Assert.That(msg, Does.Contain("has been added").IgnoreCase);
            Assert.That(skillsPage.IsSkillPresent(data.Skill), Is.True);
        }

        [Test, Order(2)]
        public void TC_SKILL_002_EditSkill_ShouldShowUpdated_AndRowUpdated()
        {
            var data = JsonReader.ReadJson<EditSkillCaseData>(DataFolder + "TC_SKILL_002.json");

            Assert.That(skillsPage.IsSkillPresent(data.ExistingSkill), Is.True,
                "Precondition failed: Existing skill not present for edit test.");

            skillsPage.EditSkill(data.ExistingSkill, data.NewSkill, string.IsNullOrWhiteSpace(data.Level) ? null : data.Level);

            var msg = skillsPage.GetAnyMessage();
            Assert.That(msg, Does.Contain("has been updated").IgnoreCase);

            Assert.That(skillsPage.IsSkillPresent(data.NewSkill), Is.True);
            Assert.That(skillsPage.IsSkillPresent(data.ExistingSkill), Is.False);
        }

        [Test, Order(3)]
        public void TC_SKILL_003_AddDuplicateSkill_ShouldNotIncreaseRowCount_AndShowDuplicateMessage()
        {
            var data = JsonReader.ReadJson<AddSkillCaseData>(DataFolder + "TC_SKILL_003.json");

            Assert.That(skillsPage.IsSkillPresent(data.Skill), Is.True,
                "Precondition failed: Skill not present for duplicate test.");

            int before = skillsPage.GetRowCount();

            skillsPage.ClickAddNew();
            skillsPage.EnterSkillAndLevel(data.Skill, data.Level);
            skillsPage.ClickAdd();

            string msg = skillsPage.GetAnyMessage();
            int after = skillsPage.GetRowCount();

            Assert.That(after, Is.EqualTo(before),
                $"Duplicate skill was added as new row (BUG). Message: '{msg}'");

            Assert.That(msg, Does.Contain("duplicated").IgnoreCase);
        }

        [Test, Order(4)]
        public void TC_SKILL_004_NumericSkill_ShouldShowValidation_AndNotBeAdded()
        {
            var data = JsonReader.ReadJson<AddSkillCaseData>(DataFolder + "TC_SKILL_004.json");

            skillsPage.ClickAddNew();
            skillsPage.EnterSkillAndLevel(data.Skill, data.Level);
            skillsPage.ClickAdd();

            var msg = skillsPage.GetAnyMessage();
            Assert.That(msg, Does.Contain("enter valid skill").IgnoreCase);

            Assert.That(skillsPage.IsSkillPresent(data.Skill), Is.False,
                "Numeric skill should not be added but it exists in table (BUG).");
        }

        [Test, Order(5)]
        public void TC_SKILL_005_SpecialCharSkill_ShouldShowValidation_AndNotBeAdded()
        {
            var data = JsonReader.ReadJson<AddSkillCaseData>(DataFolder + "TC_SKILL_005.json");

            skillsPage.ClickAddNew();
            skillsPage.EnterSkillAndLevel(data.Skill, data.Level);
            skillsPage.ClickAdd();

            var msg = skillsPage.GetAnyMessage();
            Assert.That(msg, Does.Contain("enter valid skill").IgnoreCase);

            Assert.That(skillsPage.IsSkillPresent(data.Skill), Is.False,
                "Special character skill should not be added but it exists in table (BUG).");
        }

        [Test, Order(6)]
        public void TC_SKILL_006_DeleteSkill_ShouldShowDeleted_AndRowRemoved()
        {
            var data = JsonReader.ReadJson<DeleteSkillCaseData>(DataFolder + "TC_SKILL_006.json");

            Assert.That(skillsPage.IsSkillPresent(data.Skill), Is.True,
                "Precondition failed: Skill not present for delete test.");

            skillsPage.DeleteSkill(data.Skill);

            var msg = skillsPage.GetAnyMessage();
            Assert.That(msg, Does.Contain("has been deleted").IgnoreCase);

            Assert.That(skillsPage.IsSkillPresent(data.Skill), Is.False);
        }

        [Test, Order(7)]
        public void TC_SKILL_007_EmptySkill_ShouldShowValidation()
        {
            var data = JsonReader.ReadJson<AddSkillCaseData>(DataFolder + "TC_SKILL_007.json");

            skillsPage.ClickAddNew();
            skillsPage.EnterSkillAndLevel(data.Skill, data.Level);
            skillsPage.ClickAdd();

            var msg = skillsPage.GetAnyMessage();
            Assert.That(msg, Does.Contain("please enter skill and experience level").IgnoreCase);
        }

        [Test, Order(8)]
        public void TC_SKILL_008_EmptyLevel_ShouldShowValidation()
        {
            var data = JsonReader.ReadJson<AddSkillCaseData>(DataFolder + "TC_SKILL_008.json");

            skillsPage.ClickAddNew();
            skillsPage.EnterSkillAndLevel(data.Skill, data.Level);
            skillsPage.ClickAdd();

            var msg = skillsPage.GetAnyMessage();
            Assert.That(msg, Does.Contain("please enter skill and experience level").IgnoreCase);
        }

        // TC_SKILL_009 is manual (no internet) - ignored in automation

        [Test, Order(10)]
        public void TC_SKILL_010_Cleanup_DeleteAllSkills()
        {
            skillsPage.DeleteAllSkills();
            Assert.That(skillsPage.GetRowCount(), Is.EqualTo(0));
        }
    }
}
