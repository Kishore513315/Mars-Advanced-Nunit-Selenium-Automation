using System.IO;
using Newtonsoft.Json;

namespace Mars_Advanced_Nunit_Selenium_Automation.Utilities
{
    public static class JsonReader
    {
        public static T ReadJson<T>(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"JSON file not found at: {filePath}");
            }

            string jsonContent = File.ReadAllText(filePath);

            return JsonConvert.DeserializeObject<T>(jsonContent);
        }
    }
}
