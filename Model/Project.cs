using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeProject.Model
{
    public class Project
    {
        public int ProjectId { get; set; }


        [Required]
        [MaxLength(150)]
        public string Title { get; set; } = string.Empty;


        // Many-to-Many with Employees
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
