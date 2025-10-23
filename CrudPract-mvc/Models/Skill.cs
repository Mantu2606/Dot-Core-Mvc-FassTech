namespace CrudPract_mvc.Models
{
    public class Skill
    {
        public int Id { get; set; }
        public string SkillName { get; set; }

        public ICollection<EmployeeSkill> EmployeeSkills { get; set; } = new List<EmployeeSkill>();
    }
}
