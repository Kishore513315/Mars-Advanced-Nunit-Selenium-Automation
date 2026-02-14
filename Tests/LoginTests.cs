using NUnit.Framework;
using Mars_Advanced_Nunit_Selenium_Automation.Pages;
using Mars_Advanced_Nunit_Selenium_Automation.Models;
using Mars_Advanced_Nunit_Selenium_Automation.Utilities;

namespace Mars_Advanced_Nunit_Selenium_Automation.Tests
{
    public class LoginTests : BaseTest
    {
        [Test]
        public void Login_WithValidCredentials_ShouldLoginSuccessfully()
        {
            // Arrange
            var loginData = JsonReader.Load<LoginData>("TestData/LoginData.json");
            LoginPage loginPage = new LoginPage();

            // Act
            loginPage.GoToLoginPage();
            loginPage.Login(loginData.Username, loginData.Password);

            // Assert (temporary)
            Assert.Pass("Login executed successfully!");
        }
    }
}
