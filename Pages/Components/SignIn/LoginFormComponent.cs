using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace Mars_Advanced_Nunit_Selenium_Automation.Pages.Components.SignIn
{
    public class LoginFormComponent
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        private readonly By EmailField = By.Name("email");
        private readonly By PasswordField = By.Name("password");
        private readonly By LoginBtn = By.XPath("//button[contains(text(),'Login')]");

        public LoginFormComponent(IWebDriver driver, WebDriverWait wait)
        {
            this.driver = driver ?? throw new ArgumentNullException(nameof(driver));
            this.wait = wait ?? throw new ArgumentNullException(nameof(wait));
        }

        public void Login(string username, string password)
        {
            var email = wait.Until(ExpectedConditions.ElementIsVisible(EmailField));
            email.Clear();
            email.SendKeys(username);

            var pwd = wait.Until(ExpectedConditions.ElementIsVisible(PasswordField));
            pwd.Clear();
            pwd.SendKeys(password);

            wait.Until(ExpectedConditions.ElementToBeClickable(LoginBtn)).Click();
        }
    }
}