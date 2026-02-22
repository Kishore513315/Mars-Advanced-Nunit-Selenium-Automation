namespace Mars_Advanced_Nunit_Selenium_Automation.Models
{
    public class AddLanguageCaseData
    {
        public string Language { get; set; } = "";
        public string Level { get; set; } = "";
    }

    public class EditLanguageCaseData
    {
        public string ExistingLanguage { get; set; } = "";
        public string NewLanguage { get; set; } = "";
        public string Level { get; set; } = "";
    }

    public class DeleteLanguageCaseData
    {
        public string Language { get; set; } = "";
    }

    public class BulkLanguageCaseData
    {
        public string[] Languages { get; set; } = System.Array.Empty<string>();
        public string Level { get; set; } = "";
    }
}
