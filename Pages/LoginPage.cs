using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Mars_Advanced_Nunit_Selenium_Automation.Drivers;
using System;
using Mars_Advanced_Nunit_Selenium_Automation.Pages.Components.Shared;
using Mars_Advanced_Nunit_Selenium_Automation.Pages.Components.SignIn;

namespace Mars_Advanced_Nunit_Selenium_Automation.Pages
{
    public class LoginPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        private readonly HeaderComponent header;
        private readonly LoginFormComponent loginForm;

        public LoginPage()
        {
            driver = DriverFactory.Driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            header = new HeaderComponent(driver, wait);
            loginForm = new LoginFormComponent(driver, wait);
        }

        public void GoToLoginPage()
        {
            header.ClickSignIn();
        }

        public void Login(string username, string password)
        {
            loginForm.Login(username, password);
        }

        public string GetGreetingText()
        {
            return header.GetGreetingText();
        }

        public bool IsGreetingVisible()
        {
            return header.IsGreetingVisible();
        }
    }
}