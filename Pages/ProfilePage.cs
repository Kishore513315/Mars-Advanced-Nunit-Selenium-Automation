using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using Mars_Advanced_Nunit_Selenium_Automation.Drivers;
using System;

namespace Mars_Advanced_Nunit_Selenium_Automation.Pages
{
    public class ProfilePage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        public ProfilePage()
        {
            driver = DriverFactory.Driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
        }

        // ✅ Edit icons (your XPaths)
        private By AvailabilityEditIcon =>
            By.XPath("/html/body/div[1]/div/section[2]/div/div/div/div[2]/div/div/div/div/div/div[3]/div/div[2]/div/span/i");

        private By HoursEditIcon =>
            By.XPath("/html/body/div[1]/div/section[2]/div/div/div/div[2]/div/div/div/div/div/div[3]/div/div[3]/div/span/i");

        private By EarnTargetEditIcon =>
            By.XPath("/html/body/div[1]/div/section[2]/div/div/div/div[2]/div/div/div/div/div/div[3]/div/div[4]/div/span/i");

        // ✅ Dropdowns (EXACT XPaths you provided)
        private By AvailabilitySelect =>
            By.XPath("//*[@id='account-profile-section']/div/section[2]/div/div/div/div[2]/div/div/div/div/div/div[3]/div/div[2]/div/span/select");

        private By HoursSelect =>
            By.XPath("/html/body/div[1]/div/section[2]/div/div/div/div[2]/div/div/div/div/div/div[3]/div/div[3]/div/span/select");

        private By EarnTargetSelect =>
            By.XPath("/html/body/div[1]/div/section[2]/div/div/div/div[2]/div/div/div/div/div/div[3]/div/div[4]/div/span/select");

        // Toast
        private By ToastMessage => By.CssSelector(".ns-box-inner");

        // Location edit icon should not exist
        private By LocationEditIcon =>
            By.XPath("//div[contains(text(),'Location')]//i[contains(@class,'write')]");

        // ======================
        // Actions
        // ======================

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

        public string GetToastMessage()
        {
            return wait.Until(ExpectedConditions.ElementIsVisible(ToastMessage)).Text;
        }

        public bool IsLocationEditable()
        {
            return driver.FindElements(LocationEditIcon).Count > 0;
        }

        // ======================
        // Helper
        // ======================

        private void UpdateDropdown(By editIcon, By selectLocator, string preferredValue)
        {
            // Click edit icon (JS fallback)
            var icon = wait.Until(ExpectedConditions.ElementToBeClickable(editIcon));
            TryClick(icon);

            // Wait for select to exist & be visible
            var selectEl = wait.Until(ExpectedConditions.ElementIsVisible(selectLocator));

            // Scroll into view (helps when left panel is partly off-screen)
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", selectEl);

            var select = new SelectElement(selectEl);

            // If preferred value is different from current, select it.
            // If it's same as current (common), automatically switch to a different option.
            string current = select.SelectedOption.Text.Trim();
            string preferred = (preferredValue ?? "").Trim();

            if (!string.IsNullOrWhiteSpace(preferred) &&
                !preferred.Equals(current, StringComparison.OrdinalIgnoreCase))
            {
                select.SelectByText(preferred);
                return;
            }

            // Choose first different option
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
