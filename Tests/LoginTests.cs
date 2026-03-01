using NUnit.Framework;
using Mars_Advanced_Nunit_Selenium_Automation.Drivers;
using Mars_Advanced_Nunit_Selenium_Automation.Pages;
using Mars_Advanced_Nunit_Selenium_Automation.Utilities;
using Mars_Advanced_Nunit_Selenium_Automation.Models;

namespace Mars_Advanced_Nunit_Selenium_Automation.Tests
{
    public class LoginTests
    {
        private LoginData loginData;

        [SetUp]
        public void Setup()
        {
            DriverFactory.InitDriver();
            loginData = JsonReader.ReadJson<LoginData>("TestData/LoginData.json");
        }

        [TearDown]
        public void TearDown()
        {
            DriverFactory.QuitDriver();
        }

        [Test]
        public void Login_WithValidCredentials_ShouldLoginSuccessfully()
        {
            LoginPage loginPage = new LoginPage();

            loginPage.GoToLoginPage();
            loginPage.Login(loginData.Username, loginData.Password);

            // Assert login succeeded by checking greeting in header
            Assert.That(loginPage.IsGreetingVisible(), Is.True, "Greeting 'Hi <name>' was not visible after login.");

            string greeting = loginPage.GetGreetingText();
            Assert.That(greeting, Does.Contain("Hi"), $"Unexpected greeting text: {greeting}");
            Assert.That(greeting, Does.Contain("Kishore"), $"Expected greeting to contain 'Kishore' but was: {greeting}");
        }
    }
}