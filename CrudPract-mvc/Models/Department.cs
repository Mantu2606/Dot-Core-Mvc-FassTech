using System.ComponentModel.DataAnnotations;

namespace CrudPract_mvc.Models
{
    public class Department
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Department name is required")]
        [StringLength(100, ErrorMessage = "Department name cannot exceed 100 characters")]
        public string DeptName { get; set; } = string.Empty;
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
