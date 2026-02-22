namespace Mars_Advanced_Nunit_Selenium_Automation.Models
{
    public class AddSkillCaseData
    {
        public string Skill { get; set; } = string.Empty;
        public string Level { get; set; } = string.Empty;
    }

    public class EditSkillCaseData
    {
        public string ExistingSkill { get; set; } = string.Empty;
        public string NewSkill { get; set; } = string.Empty;
        public string Level { get; set; } = string.Empty; 
    }

    public class DeleteSkillCaseData
    {
        public string Skill { get; set; } = string.Empty;
    }
}
