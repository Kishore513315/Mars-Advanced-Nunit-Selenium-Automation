using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Linq;
using System.Threading;

namespace Mars_Advanced_Nunit_Selenium_Automation.Pages.Components.Skills
{
    public class SkillsTableComponent
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        private readonly By TableRows = By.XPath("//table/tbody/tr");
        private readonly By FirstRowDeleteIcon = By.XPath("//table/tbody/tr[1]//i[contains(@class,'remove')]");

        private readonly By InlineValidationMessage =
            By.XPath("//div[contains(@class,'ui negative message') or contains(@class,'validation') or contains(@class,'error')]");

        public SkillsTableComponent(IWebDriver driver, WebDriverWait wait)
        {
            this.driver = driver ?? throw new ArgumentNullException(nameof(driver));
            this.wait = wait ?? throw new ArgumentNullException(nameof(wait));
        }

        private By EditIcon(string skill) =>
            By.XPath($"//table//tbody//tr//td[normalize-space()='{skill}']/following-sibling::td//i[contains(@class,'write')]");

        private By DeleteIcon(string skill) =>
            By.XPath($"//table//tbody//tr//td[normalize-space()='{skill}']/following-sibling::td//i[contains(@class,'remove')]");

        public int GetRowCount()
        {
            return driver.FindElements(TableRows).Count;
        }

        public bool IsSkillPresent(string skill)
        {
            return driver.FindElements(By.XPath($"//table//tbody//tr//td[normalize-space()='{skill}']")).Count > 0;
        }

        public bool IsAddNewUsable(By addNewButtonLocator)
        {
            var els = driver.FindElements(addNewButtonLocator);
            if (els.Count == 0) return false;
            return els.Any(e => e.Displayed && e.Enabled);
        }

        public void ClickEdit(string existingSkill)
        {
            var edit = wait.Until(ExpectedConditions.ElementToBeClickable(EditIcon(existingSkill)));
            ScrollIntoView(edit);
            SafeClick(edit);
        }

        public void DeleteSkill(string skill)
        {
            var del = wait.Until(ExpectedConditions.ElementToBeClickable(DeleteIcon(skill)));
            ScrollIntoView(del);
            SafeClick(del);
        }

        public void DeleteAllRows()
        {
            while (driver.FindElements(TableRows).Count > 0)
            {
                try
                {
                    var del = wait.Until(ExpectedConditions.ElementIsVisible(FirstRowDeleteIcon));
                    ScrollIntoView(del);
                    SafeClick(del);
                    Thread.Sleep(400);
                }
                catch (StaleElementReferenceException) { }
                catch (WebDriverTimeoutException) { }
            }
        }

        public string GetInlineValidationIfAny()
        {
            Thread.Sleep(250);

            var inline = driver.FindElements(InlineValidationMessage);
            if (inline.Count > 0)
            {
                var txt = inline.First().Text.Trim();
                if (!string.IsNullOrWhiteSpace(txt)) return txt;
            }

            return string.Empty;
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
