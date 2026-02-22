using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using Mars_Advanced_Nunit_Selenium_Automation.Drivers;
using System;
using System.Linq;
using System.Threading;

namespace Mars_Advanced_Nunit_Selenium_Automation.Pages
{
    public class SkillsPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        public SkillsPage()
        {
            driver = DriverFactory.Driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
        }

        private By SkillsTab => By.CssSelector("a[data-tab='second']");

        private By AddNewButton => By.XPath("//div[@class='ui teal button']");
        private By SkillInput => By.CssSelector("input[placeholder='Add Skill']");
        private By LevelDropdown => By.CssSelector("select[name='level']");
        private By AddButton => By.CssSelector("input[value='Add']");
        private By UpdateButton => By.CssSelector("input[value='Update']");
        private By CancelButton => By.XPath("//input[@value='Cancel' or @value='Cancel ']");

        private By ToastMessage => By.CssSelector(".ns-box-inner, div.ns-box-inner, div[role='alert']");
        private By InlineValidationMessage =>
            By.XPath("//div[contains(@class,'ui negative message') or contains(@class,'validation') or contains(@class,'error')]");

        private By TableAny => By.XPath("//table");
        private By TableRows => By.XPath("//table/tbody/tr");

        private By EditIcon(string skill) =>
            By.XPath($"//table//tbody//tr//td[normalize-space()='{skill}']/following-sibling::td//i[contains(@class,'write')]");

        private By DeleteIcon(string skill) =>
            By.XPath($"//table//tbody//tr//td[normalize-space()='{skill}']/following-sibling::td//i[contains(@class,'remove')]");

        private By FirstRowDeleteIcon =>
            By.XPath("//table/tbody/tr[1]//i[contains(@class,'remove')]");

        public void GoToSkillsTab()
        {
            var tab = wait.Until(ExpectedConditions.ElementToBeClickable(SkillsTab));
            TryClick(tab);

            // Ensure table exists
            wait.Until(ExpectedConditions.ElementExists(TableAny));
        }

        public void ClickAddNew()
        {
            var btn = wait.Until(ExpectedConditions.ElementIsVisible(AddNewButton));
            ScrollIntoView(btn);
            TryClick(btn);

            // Ensure input is visible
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
            TryClick(add);
        }

        public void ClickUpdate()
        {
            var update = wait.Until(ExpectedConditions.ElementToBeClickable(UpdateButton));
            TryClick(update);
        }

        public void EditSkill(string existingSkill, string newSkill, string? newLevel = null)
        {
            var edit = wait.Until(ExpectedConditions.ElementToBeClickable(EditIcon(existingSkill)));
            ScrollIntoView(edit);
            TryClick(edit);

            var input = wait.Until(ExpectedConditions.ElementIsVisible(SkillInput));
            input.Clear();
            input.SendKeys(newSkill);

            if (!string.IsNullOrWhiteSpace(newLevel))
            {
                var dropdownEl = wait.Until(ExpectedConditions.ElementIsVisible(LevelDropdown));
                var select = new SelectElement(dropdownEl);
                select.SelectByText(newLevel);
            }

            ClickUpdate();
        }

        public void DeleteSkill(string skill)
        {
            var del = wait.Until(ExpectedConditions.ElementToBeClickable(DeleteIcon(skill)));
            ScrollIntoView(del);
            TryClick(del);
        }

        public int GetRowCount()
        {
            return driver.FindElements(TableRows).Count;
        }

        public bool IsSkillPresent(string skill)
        {
            return driver.FindElements(By.XPath($"//table//tbody//tr//td[normalize-space()='{skill}']")).Count > 0;
        }

        public bool IsAddNewUsable()
        {
            var els = driver.FindElements(AddNewButton);
            if (els.Count == 0) return false;
            return els.Any(e => e.Displayed && e.Enabled);
        }

        public string GetAnyMessage()
        {
            Thread.Sleep(250);

            var inline = driver.FindElements(InlineValidationMessage);
            if (inline.Count > 0)
            {
                var txt = inline.First().Text.Trim();
                if (!string.IsNullOrWhiteSpace(txt)) return txt;
            }

            var toast = driver.FindElements(ToastMessage);
            if (toast.Count > 0)
            {
                var txt = toast.First().Text.Trim();
                if (!string.IsNullOrWhiteSpace(txt)) return txt;
            }

            return "No message displayed";
        }

        public void DeleteAllSkills()
        {
            GoToSkillsTab();

            while (driver.FindElements(TableRows).Count > 0)
            {
                try
                {
                    var del = wait.Until(ExpectedConditions.ElementIsVisible(FirstRowDeleteIcon));
                    ScrollIntoView(del);
                    TryClick(del);
                    Thread.Sleep(400);
                }
                catch (StaleElementReferenceException)
                {
                }
                catch (WebDriverTimeoutException)
                {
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

        private void ScrollIntoView(IWebElement element)
        {
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", element);
        }
    }
}
