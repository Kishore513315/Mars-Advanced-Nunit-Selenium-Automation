using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Linq;

namespace Mars_Advanced_Nunit_Selenium_Automation.Pages.Components.Skills
{
    public class SkillsFormComponent
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        // Keeping your locators exactly as-is
        private readonly By AddNewButton = By.XPath("//div[@class='ui teal button']");
        private readonly By SkillInput = By.CssSelector("input[placeholder='Add Skill']");
        private readonly By LevelDropdown = By.CssSelector("select[name='level']");
        private readonly By AddButton = By.CssSelector("input[value='Add']");
        private readonly By UpdateButton = By.CssSelector("input[value='Update']");
        private readonly By CancelButton = By.XPath("//input[@value='Cancel' or @value='Cancel ']");

        public SkillsFormComponent(IWebDriver driver, WebDriverWait wait)
        {
            this.driver = driver ?? throw new ArgumentNullException(nameof(driver));
            this.wait = wait ?? throw new ArgumentNullException(nameof(wait));
        }

        public void ClickAddNew()
        {
            var btn = wait.Until(ExpectedConditions.ElementIsVisible(AddNewButton));
            ScrollIntoView(btn);
            SafeClick(btn);

            wait.Until(ExpectedConditions.ElementIsVisible(SkillInput));
        }

        public void EnterSkillAndLevel(string skill, string level)
        {
            var input = wait.Until(ExpectedConditions.ElementIsVisible(SkillInput));
            input.Clear();

            if (skill != null)
                input.SendKeys(skill);

            if (!string.IsNullOrWhiteSpace(level))
            {
                var dropdownEl = wait.Until(ExpectedConditions.ElementIsVisible(LevelDropdown));
                var select = new SelectElement(dropdownEl);
                select.SelectByText(level);
            }
        }

        public void ClickAdd()
        {
            var add = wait.Until(ExpectedConditions.ElementToBeClickable(AddButton));
            SafeClick(add);
        }

        public void ClickUpdate()
        {
            var update = wait.Until(ExpectedConditions.ElementToBeClickable(UpdateButton));
            SafeClick(update);
        }

        public void ClickCancelIfVisible()
        {
            var cancel = driver.FindElements(CancelButton).FirstOrDefault(e => e.Displayed && e.Enabled);
            if (cancel != null)
                SafeClick(cancel);
        }

        private void SafeClick(IWebElement element)
        {
            try { element.Click(); }
            catch { ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element); }
        }

        private void ScrollIntoView(IWebElement element)
        {
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", element);
        }
    }
}