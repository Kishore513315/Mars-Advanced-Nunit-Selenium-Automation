using OpenQA.Selenium;
using Mars_Advanced_Nunit_Selenium_Automation.Drivers;

namespace Mars_Advanced_Nunit_Selenium_Automation.Pages
{
    public class LoginPage
    {
        private IWebDriver driver;

        public LoginPage()
        {
            driver = DriverFactory.Driver;
        }

        // ✅ Best Locators
        private IWebElement SignInButton => driver.FindElement(By.XPath("//a[contains(text(),'Sign In')]"));
        private IWebElement EmailInput => driver.FindElement(By.Name("email"));

        private IWebElement PasswordInput => driver.FindElement(By.Name("password"));

        private IWebElement LoginButton => driver.FindElement(By.XPath("//button[contains(text(),'Login')]"));

        // Actions

        public void GoToLoginPage()
        {
            SignInButton.Click();
        }
        public void Login(string username, string password)
        {
            EmailInput.Clear();
            EmailInput.SendKeys(username);

            PasswordInput.Clear();
            PasswordInput.SendKeys(password);

            LoginButton.Click();
        }
    }
}
