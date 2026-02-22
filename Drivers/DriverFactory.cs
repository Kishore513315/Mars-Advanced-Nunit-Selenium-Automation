using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Mars_Advanced_Nunit_Selenium_Automation.Utilities;

namespace Mars_Advanced_Nunit_Selenium_Automation.Drivers
{
    public static class DriverFactory
    {
        private static IWebDriver driver;

        public static IWebDriver Driver => driver;

        public static void InitDriver()
        {
            if (driver != null)
                return;

            string browser = ConfigReader.Browser;

            if (browser.Equals("Chrome"))
            {
                driver = new ChromeDriver();
            }
            else
            {
                throw new Exception("Browser not supported: " + browser);
            }

            driver.Manage().Window.Maximize();
            driver.Navigate().GoToUrl(ConfigReader.BaseUrl);
        }

        public static void QuitDriver()
        {
            if (driver != null)
            {
                driver.Quit();
                driver.Dispose();
                driver = null;
            }
        }
    }
}