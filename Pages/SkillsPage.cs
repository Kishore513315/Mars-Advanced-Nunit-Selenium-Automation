using Mars_Advanced_Nunit_Selenium_Automation.Drivers;
using Mars_Advanced_Nunit_Selenium_Automation.Pages.Components;
using Mars_Advanced_Nunit_Selenium_Automation.Pages.Components.Shared;
using Mars_Advanced_Nunit_Selenium_Automation.Pages.Components.Skills;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace Mars_Advanced_Nunit_Selenium_Automation.Pages
{
    public class SkillsPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        private readonly SkillsTabComponent tab;
        private readonly SkillsFormComponent form;
        private readonly SkillsTableComponent table;
        private readonly ToastComponent toast;

        private readonly By AddNewButton = By.XPath("//div[@class='ui teal button']");

        public SkillsPage()
        {
            driver = DriverFactory.Driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));

            tab = new SkillsTabComponent(driver, wait);
            form = new SkillsFormComponent(driver, wait);
            table = new SkillsTableComponent(driver, wait);
            toast = new ToastComponent(driver, wait);
        }

        public void GoToSkillsTab() => tab.GoToSkillsTab();

        public void ClickAddNew() => form.ClickAddNew();

        public void EnterSkillAndLevel(string skill, string level) => form.EnterSkillAndLevel(skill, level);

        public void ClickAdd() => form.ClickAdd();

        public void ClickUpdate() => form.ClickUpdate();

        public void EditSkill(string existingSkill, string newSkill, string? newLevel = null)
        {
            table.ClickEdit(existingSkill);
            form.EnterSkillAndLevel(newSkill, newLevel);
            form.ClickUpdate();
        }

        public void DeleteSkill(string skill) => table.DeleteSkill(skill);

        public int GetRowCount() => table.GetRowCount();

        public bool IsSkillPresent(string skill) => table.IsSkillPresent(skill);

        public bool IsAddNewUsable() => table.IsAddNewUsable(AddNewButton);

        public string GetAnyMessage()
        {
            var inline = table.GetInlineValidationIfAny();
            if (!string.IsNullOrWhiteSpace(inline))
                return inline;

            var msg = toast.GetToastMessage();
            return string.IsNullOrWhiteSpace(msg) ? "No message displayed" : msg;
        }

        public void DeleteAllSkills()
        {
            GoToSkillsTab();
            table.DeleteAllRows();
        }
    }
}
