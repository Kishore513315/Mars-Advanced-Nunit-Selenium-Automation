using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace Mars_Advanced_Nunit_Selenium_Automation.Pages.Components.ProfileOverview
{
    public class ProfilePreferencesComponent
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        private readonly By AvailabilityEditIcon =
            By.XPath("/html/body/div[1]/div/section[2]/div/div/div/div[2]/div/div/div/div/div/div[3]/div/div[2]/div/span/i");

        private readonly By HoursEditIcon =
            By.XPath("/html/body/div[1]/div/section[2]/div/div/div/div[2]/div/div/div/div/div/div[3]/div/div[3]/div/span/i");

        private readonly By EarnTargetEditIcon =
            By.XPath("/html/body/div[1]/div/section[2]/div/div/div/div[2]/div/div/div/div/div/div[3]/div/div[4]/div/span/i");

        private readonly By AvailabilitySelect =
            By.XPath("//*[@id='account-profile-section']/div/section[2]/div/div/div/div[2]/div/div/div/div/div/div[3]/div/div[2]/div/span/select");

        private readonly By HoursSelect =
            By.XPath("/html/body/div[1]/div/section[2]/div/div/div/div[2]/div/div/div/div/div/div[3]/div/div[3]/div/span/select");

        private readonly By EarnTargetSelect =
            By.XPath("/html/body/div[1]/div/section[2]/div/div/div/div[2]/div/div/div/div/div/div[3]/div/div[4]/div/span/select");

        public ProfilePreferencesComponent(IWebDriver driver, WebDriverWait wait)
        {
            this.driver = driver ?? throw new ArgumentNullException(nameof(driver));
            this.wait = wait ?? throw new ArgumentNullException(nameof(wait));
        }

        public void UpdateAvailability(string preferredValueFromJson)
        {
            UpdateDropdown(AvailabilityEditIcon, AvailabilitySelect, preferredValueFromJson);
        }

        public void UpdateHours(string preferredValueFromJson)
        {
            UpdateDropdown(HoursEditIcon, HoursSelect, preferredValueFromJson);
        }

        public void UpdateEarnTarget(string preferredValueFromJson)
        {
            UpdateDropdown(EarnTargetEditIcon, EarnTargetSelect, preferredValueFromJson);
        }

        private void UpdateDropdown(By editIcon, By selectLocator, string preferredValue)
        {
            var icon = wait.Until(ExpectedConditions.ElementToBeClickable(editIcon));
            TryClick(icon);

            var selectEl = wait.Until(ExpectedConditions.ElementIsVisible(selectLocator));

            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", selectEl);

            var select = new SelectElement(selectEl);

            string current = select.SelectedOption.Text.Trim();
            string preferred = (preferredValue ?? "").Trim();

            if (!string.IsNullOrWhiteSpace(preferred) &&
                !preferred.Equals(current, StringComparison.OrdinalIgnoreCase))
            {
                select.SelectByText(preferred);
                return;
            }

            foreach (var opt in select.Options)
            {
                var text = opt.Text.Trim();
                if (!string.IsNullOrWhiteSpace(text) &&
                    !text.Equals(current, StringComparison.OrdinalIgnoreCase))
                {
                    select.SelectByText(text);
                    return;
                }
            }
        }

        private void TryClick(IWebElement element)
        {
            try
            {
                element.Click();
            }
            catch
            {
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element);
            }
        }
    }
}