using Mars_Advanced_Nunit_Selenium_Automation.Drivers;
using Mars_Advanced_Nunit_Selenium_Automation.Pages.Components;
using Mars_Advanced_Nunit_Selenium_Automation.Pages.Components.Languages;
using Mars_Advanced_Nunit_Selenium_Automation.Pages.Components.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace Mars_Advanced_Nunit_Selenium_Automation.Pages
{
    public class LanguagesPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        private readonly LanguagesTabComponent tab;
        private readonly LanguagesFormComponent form;
        private readonly LanguagesTableComponent table;
        private readonly ToastComponent toast;

        private readonly By AddNewButton = By.XPath("//html/body/div[1]/div/section[2]/div/div/div/div[3]/form/div[2]/div/div[2]/div/table/thead/tr/th[3]/div");

        public LanguagesPage()
        {
            driver = DriverFactory.Driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));

            tab = new LanguagesTabComponent(driver, wait);
            form = new LanguagesFormComponent(driver, wait);
            table = new LanguagesTableComponent(driver, wait);
            toast = new ToastComponent(driver, wait);
        }

        public void GoToLanguagesTab() => tab.GoToLanguagesTab();

        public void ClickAddNew() => form.ClickAddNew();

        public void EnterLanguageAndLevel(string language, string level) => form.EnterLanguageAndLevel(language, level);

        public void ClickAdd() => form.ClickAdd();

        public void EditLanguage(string existingLanguage, string newLanguage, string? newLevel = null)
        {
            table.ClickEdit(existingLanguage);
            form.EnterLanguageAndLevel(newLanguage, newLevel);
            form.ClickUpdate();
        }

        public void DeleteLanguage(string language) => table.DeleteLanguage(language);

        public int GetRowCount() => table.GetRowCount();

        public bool IsLanguagePresent(string language) => table.IsLanguagePresent(language);

        public bool IsAddNewUsable() => table.IsAddNewUsable(AddNewButton);

        public string GetAnyMessage()
        {
            var inline = table.GetInlineValidationIfAny();
            if (!string.IsNullOrWhiteSpace(inline))
                return inline;

            var msg = toast.GetToastMessage();
            return string.IsNullOrWhiteSpace(msg) ? "No message displayed" : msg;
        }

        public void DeleteAllLanguages()
        {
            GoToLanguagesTab();
            table.DeleteAllRows();
        }
    }
}
