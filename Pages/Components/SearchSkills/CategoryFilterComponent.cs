using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace Mars_Advanced_Nunit_Selenium_Automation.Pages.Components.SearchSkills
{
    public class CategoryFilterComponent
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        private readonly By allCategories = By.XPath("/html/body/div/div/div/div[2]/div/section/div/div[1]/div[1]/div/a[1]/b");
        private readonly By testAutomationCategory = By.XPath("//a[contains(@class,'category')][contains(.,'Test Automation')]");
        private readonly By seleniumSubCategory = By.XPath("//b[normalize-space()='Selenium']");
        private readonly By apiTestingSubCategory = By.XPath("//a[contains(@class,'category')][contains(.,'API Testing')]");

        public CategoryFilterComponent(IWebDriver driver, WebDriverWait wait)
        {
            this.driver = driver ?? throw new ArgumentNullException(nameof(driver));
            this.wait = wait ?? throw new ArgumentNullException(nameof(wait));
        }

        public void ClickAllCategories()
        {
            wait.Until(ExpectedConditions.ElementToBeClickable(allCategories));
            driver.FindElement(allCategories).Click();
        }

        public void ClickTestAutomation()
        {
            wait.Until(ExpectedConditions.ElementToBeClickable(testAutomationCategory));
            driver.FindElement(testAutomationCategory).Click();
        }

        public void ClickSeleniumSubCategory()
        {
            wait.Until(ExpectedConditions.ElementToBeClickable(seleniumSubCategory));
            driver.FindElement(seleniumSubCategory).Click();
        }

        public void ClickApiTestingSubCategory()
        {
            wait.Until(ExpectedConditions.ElementToBeClickable(apiTestingSubCategory));
            driver.FindElement(apiTestingSubCategory).Click();
        }
    }
}