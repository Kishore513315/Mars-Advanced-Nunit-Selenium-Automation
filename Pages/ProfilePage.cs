using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Mars_Advanced_Nunit_Selenium_Automation.Drivers;
using System;
using Mars_Advanced_Nunit_Selenium_Automation.Pages.Components.Shared;
using Mars_Advanced_Nunit_Selenium_Automation.Pages.Components.ProfileOverview;

namespace Mars_Advanced_Nunit_Selenium_Automation.Pages
{
    public class ProfilePage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        private readonly ProfilePreferencesComponent preferences;
        private readonly ToastComponent toast;
        private readonly LocationComponent location;

        public ProfilePage()
        {
            driver = DriverFactory.Driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));

            preferences = new ProfilePreferencesComponent(driver, wait);
            toast = new ToastComponent(driver, wait);
            location = new LocationComponent(driver, wait);
        }

        public void UpdateAvailability(string preferredValueFromJson)
        {
            preferences.UpdateAvailability(preferredValueFromJson);
        }

        public void UpdateHours(string preferredValueFromJson)
        {
            preferences.UpdateHours(preferredValueFromJson);
        }

        public void UpdateEarnTarget(string preferredValueFromJson)
        {
            preferences.UpdateEarnTarget(preferredValueFromJson);
        }

        public string GetToastMessage()
        {
            return toast.GetToastMessage();
        }

        public bool IsLocationEditable()
        {
            return location.IsLocationEditable();
        }
    }
}