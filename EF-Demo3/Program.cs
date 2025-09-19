using System.Collections.Generic;
using EF_Demo3.Context;
using EF_Demo3.Models;

class Program
{
    static void Main(string[] args)
    {
        using CompanyDBcontext_2 context = new CompanyDBcontext_2();

        
        //List<Department> departments = new List<Department>()
        //{
        //    new Department { Name = "IT2", dateofcreation = DateTime.Now },
        //    new Department { Name = "HR3", dateofcreation = DateTime.Now },
        //    new Department { Name = "Finance4", dateofcreation = DateTime.Now }
        //};
        //context.AddRange(departments);
        //context.SaveChanges();
        //Console.WriteLine("Departments added successfully!");


        var departments = context.Departments.FirstOrDefault(x=> x.DepartmentId == 10);
        if (departments != null)
        {
            //context.Departments.Remove(departments);
            //context.SaveChanges();
            Console.WriteLine($"Id=> {departments.DepartmentId},Name=> {departments.Name}");
        }
        else
        {
            Console.WriteLine("Department not found.");
        } 

    }
}