using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeProject.Model
{

    public class Department
    {
        public int DepartmentId { get; set; }


        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;


        // 1..* Employees
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }

}
