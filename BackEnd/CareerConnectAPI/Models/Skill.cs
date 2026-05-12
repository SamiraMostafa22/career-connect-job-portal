namespace CareerConnectAPI.Models
{
    public class Skill
    {
        public int Id { get; set; }

        public string SkillName { get; set; } = "";

        public List<ApplicantSkill> ApplicantSkills { get; set; } = new();
    }
}
