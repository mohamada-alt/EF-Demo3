using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Demo3.Models
{
    //public class Department
    //{
    //    //[Key]
    //    public int DeptId { get; set; }
    //    public string Name { get; set; }
    //    public DateTime dateofcreation { get; set; }
    //    public ICollection<Employee> Employees { get; set; }

    //}
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }
        public string Name { get; set; }
        public DateTime dateofcreation { get; set; }
        public ICollection<Employee> Employees { get; set; }
    }
}
