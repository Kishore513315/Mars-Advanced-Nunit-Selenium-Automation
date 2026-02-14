using Microsoft.Extensions.Configuration;
using System.IO;

namespace Mars_Advanced_Nunit_Selenium_Automation.Utilities
{
    public static class ConfigReader
    {
        private static IConfigurationRoot config;

        static ConfigReader()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json");

            config = builder.Build();
        }

        public static string BaseUrl => config["BaseUrl"];
        public static string Browser => config["Browser"];
    }
}
