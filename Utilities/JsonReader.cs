using System.IO;
using Newtonsoft.Json;

namespace Mars_Advanced_Nunit_Selenium_Automation.Utilities
{
    public static class JsonReader
    {
        public static T Load<T>(string filePath)
        {
            var json = File.ReadAllText(filePath);
            return JsonConvert.DeserializeObject<T>(json);
        }
    }
}
