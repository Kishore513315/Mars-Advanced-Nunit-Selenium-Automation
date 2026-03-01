using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace Mars_Advanced_Nunit_Selenium_Automation.Pages.Components.Languages
{
    public class LanguagesFormComponent
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        // Keeping your existing locators
        private readonly By AddNewButton = By.XPath("//html/body/div[1]/div/section[2]/div/div/div/div[3]/form/div[2]/div/div[2]/div/table/thead/tr/th[3]/div");
        private readonly By LanguageInput = By.CssSelector("input[placeholder='Add Language']");
        private readonly By LevelDropdown = By.CssSelector("select[name='level']");
        private readonly By AddButton = By.CssSelector("input[value='Add']");
        private readonly By UpdateButton = By.CssSelector("input[value='Update']");

        public LanguagesFormComponent(IWebDriver driver, WebDriverWait wait)
        {
            this.driver = driver ?? throw new ArgumentNullException(nameof(driver));
            this.wait = wait ?? throw new ArgumentNullException(nameof(wait));
        }

        public void ClickAddNew()
        {
            var btn = wait.Until(ExpectedConditions.ElementIsVisible(AddNewButton));
            ScrollIntoView(btn);
            SafeClick(btn);

            wait.Until(ExpectedConditions.ElementIsVisible(LanguageInput));
        }

        public void EnterLanguageAndLevel(string language, string level)
        {
            var input = wait.Until(ExpectedConditions.ElementIsVisible(LanguageInput));
            input.Clear();

            if (language != null)
                input.SendKeys(language);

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
