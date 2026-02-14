using NUnit.Framework;
using Mars_Advanced_Nunit_Selenium_Automation.Drivers;

namespace Mars_Advanced_Nunit_Selenium_Automation.Tests
{
    public class BaseTest
    {
        [SetUp]
        public void Setup()
        {
            DriverFactory.InitDriver();
        }

        [TearDown]
        public void TearDown()
        {
            DriverFactory.QuitDriver();
        }
    }
}