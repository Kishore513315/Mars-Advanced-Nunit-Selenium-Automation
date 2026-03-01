using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace Mars_Advanced_Nunit_Selenium_Automation.Pages.Components.SearchSkills
{
    public class DeliveryFilterComponent
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        private readonly By onlineFilter = By.XPath("/html/body/div/div/div/div[2]/div/section/div/div[1]/div[5]/button[1]");
        private readonly By onsiteFilter = By.XPath("/html/body/div/div/div/div[2]/div/section/div/div[1]/div[5]/button[2]");
        private readonly By showAllFilter = By.XPath("/html/body/div/div/div/div[2]/div/section/div/div[1]/div[5]/button[3]");

        public DeliveryFilterComponent(IWebDriver driver, WebDriverWait wait)
        {
            this.driver = driver ?? throw new ArgumentNullException(nameof(driver));
            this.wait = wait ?? throw new ArgumentNullException(nameof(wait));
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
    }
}
