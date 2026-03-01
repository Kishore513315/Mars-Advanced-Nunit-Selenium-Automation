using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace Mars_Advanced_Nunit_Selenium_Automation.Pages.Components.ProfileOverview
{
    public class LocationComponent
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        private readonly By ProfileSection = By.Id("account-profile-section");

        private readonly By LocationEditIcon =
            By.XPath("//div[contains(text(),'Location')]//i[contains(@class,'write')]");

        public LocationComponent(IWebDriver driver, WebDriverWait wait)
        {
            this.driver = driver ?? throw new ArgumentNullException(nameof(driver));
            this.wait = wait ?? throw new ArgumentNullException(nameof(wait));
        }

        public bool IsLocationEditable()
        {
            wait.Until(ExpectedConditions.ElementIsVisible(ProfileSection));
            return driver.FindElements(LocationEditIcon).Count > 0;
        }
    }
}