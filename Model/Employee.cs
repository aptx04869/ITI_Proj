using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeProject.Model
{
    public class Employee
    {
        public int EmployeeId { get; set; }


        [Required]
        [MaxLength(150)]
        public string FullName { get; set; } = string.Empty;


        // Optional FK to Department (employee may be unassigned)
        public int? DepartmentId { get; set; }
        public Department? Department { get; set; }


        // Many-to-Many with Projects
        public ICollection<Project> Projects { get; set; } = new List<Project>();
    }
}
