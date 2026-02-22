using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using Mars_Advanced_Nunit_Selenium_Automation.Drivers;
using Mars_Advanced_Nunit_Selenium_Automation.Pages;
using Mars_Advanced_Nunit_Selenium_Automation.Utilities;
using Mars_Advanced_Nunit_Selenium_Automation.Models;
using System;
using System.IO;
using AventStack.ExtentReports;
using Mars_Advanced_Nunit_Selenium_Automation.Reports;
using NUnit.Framework.Interfaces;

namespace Mars_Advanced_Nunit_Selenium_Automation.Tests
{
    public class BaseTest
    {
        protected IWebDriver driver;
        private WebDriverWait wait;
        protected ExtentTest? extentTest;

        [OneTimeSetUp]
        public void ReportOneTimeSetup()
        {
            ExtentReportManager.InitReport();
        }

        [SetUp]
        public void OneTimeSetup()
        {
            extentTest = ExtentReportManager.Extent.CreateTest(TestContext.CurrentContext.Test.Name);

            DriverFactory.InitDriver();
            driver = DriverFactory.Driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));

            var loginData = JsonReader.ReadJson<LoginData>("TestData/LoginData.json");

            var loginPage = new LoginPage();
            loginPage.GoToLoginPage();
            loginPage.Login(loginData.Username, loginData.Password);

            wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//a[normalize-space()='Profile']"))).Click();

            wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//div[contains(@class,'ui list')]")));
        }

        [TearDown]
        public void OneTimeTearDown()
        {
            try
            {
                if (extentTest != null)
                {
                    var status = TestContext.CurrentContext.Result.Outcome.Status;
                    string message = TestContext.CurrentContext.Result.Message ?? string.Empty;

                    if (status == TestStatus.Passed)
                    {
                        extentTest.Pass("Test Passed");
                    }
                    else if (status == TestStatus.Failed)
                    {
                        extentTest.Fail($"Test Failed: {message}");

                        try
                        {
                            string screenshotPath = CaptureScreenshot(TestContext.CurrentContext.Test.Name);
                            extentTest.AddScreenCaptureFromPath(screenshotPath);
                        }
                        catch (Exception ex)
                        {
                            extentTest.Warning($"Screenshot capture failed: {ex.Message}");
                        }
                    }
                    else
                    {
                        extentTest.Skip($"Test {status}: {message}");
                    }
                }
            }
            catch
            {
            }
            finally
            {
                DriverFactory.QuitDriver();
            }
        }

        [OneTimeTearDown]
        public void ReportOneTimeTearDown()
        {
            ExtentReportManager.FlushReport();
        }

        protected string CaptureScreenshot(string testName)
        {
            if (driver == null)
                throw new InvalidOperationException("Driver is null. Cannot capture screenshot.");

            string projectDir = Path.GetFullPath(
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\")
            );

            string screenshotsDir = Path.Combine(projectDir, "Reports", "Screenshots");
            Directory.CreateDirectory(screenshotsDir);

            string safeName = string.Concat(testName.Split(Path.GetInvalidFileNameChars()));
            string fileName = $"{safeName}_{DateTime.Now:yyyyMMdd_HHmmss}.png";

            string fullPath = Path.Combine(screenshotsDir, fileName);

            Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();
            screenshot.SaveAsFile(fullPath);

            return fullPath;
        }
    }
}