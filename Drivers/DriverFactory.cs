using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Mars_Advanced_Nunit_Selenium_Automation.Utilities;

namespace Mars_Advanced_Nunit_Selenium_Automation.Drivers
{
    public class DriverFactory
    {
        public static IWebDriver Driver;

        public static void InitDriver()
        {
            string browser = ConfigReader.Browser;

            if (browser.Equals("Chrome"))
            {
                Driver = new ChromeDriver();
            }

            Driver.Manage().Window.Maximize();
            Driver.Navigate().GoToUrl(ConfigReader.BaseUrl);
        }

        public static void QuitDriver()
        {
            Driver.Quit();
        }
    }
}