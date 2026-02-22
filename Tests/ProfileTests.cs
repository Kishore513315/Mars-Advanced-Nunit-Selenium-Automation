using NUnit.Framework;
using Mars_Advanced_Nunit_Selenium_Automation.Models;
using Mars_Advanced_Nunit_Selenium_Automation.Pages;
using Mars_Advanced_Nunit_Selenium_Automation.Utilities;

namespace Mars_Advanced_Nunit_Selenium_Automation.Tests
{
    public class ProfileTests : BaseTest
    {
        private ProfilePage profilePage;
        private ProfileData profileData;

        [SetUp]
        public void ProfileSetup()
        {
            profilePage = new ProfilePage();

            profileData = JsonReader.ReadJson<ProfileData>(
                "TestData/ProfileData.json"
            );
        }

        // ================= TEST CASES =================

        [Test]
        public void UpdateAvailability_ShouldShowAvailabilityUpdatedNotification()
        {
            profilePage.UpdateAvailability(profileData.Availability);

            string toast = profilePage.GetToastMessage();

            Assert.That(toast, Does.Contain("Availability updated"));
        }

        [Test]
        public void UpdateHours_ShouldShowHoursUpdatedNotification()
        {
            profilePage.UpdateHours(profileData.Hours);

            string toast = profilePage.GetToastMessage();

            Assert.That(toast, Does.Contain("Hours updated"));
        }

        [Test]
        public void UpdateEarnTarget_ShouldShowEarnTargetUpdatedNotification()
        {
            profilePage.UpdateEarnTarget(profileData.EarnTarget);

            string toast = profilePage.GetToastMessage();

            Assert.That(toast, Does.Contain("Earn Target updated"));
        }

        [Test]
        public void Location_ShouldNotBeEditable()
        {
            bool editable = profilePage.IsLocationEditable();

            Assert.That(editable, Is.False,
                "Edit icon should NOT be visible for Location");
        }
    }
}