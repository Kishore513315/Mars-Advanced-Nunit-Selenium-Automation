using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using Mars_Advanced_Nunit_Selenium_Automation.Drivers;
using System;

namespace Mars_Advanced_Nunit_Selenium_Automation.Pages
{
    public class LoginPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        public LoginPage()
        {
            driver = DriverFactory.Driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        private readonly By SignInBtn = By.XPath("//a[contains(text(),'Sign In')]");
        private readonly By EmailField = By.Name("email");
        private readonly By PasswordField = By.Name("password");
        private readonly By LoginBtn = By.XPath("//button[contains(text(),'Login')]");

        public void GoToLoginPage()
        {
            wait.Until(ExpectedConditions.ElementToBeClickable(SignInBtn)).Click();
        }

        public void Login(string username, string password)
        {
            wait.Until(ExpectedConditions.ElementIsVisible(EmailField)).Clear();
            driver.FindElement(EmailField).SendKeys(username);

            wait.Until(ExpectedConditions.ElementIsVisible(PasswordField)).Clear();
            driver.FindElement(PasswordField).SendKeys(password);

            wait.Until(ExpectedConditions.ElementToBeClickable(LoginBtn)).Click();
        }
    }
}
