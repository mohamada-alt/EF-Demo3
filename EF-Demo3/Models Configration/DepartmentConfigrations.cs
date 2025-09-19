using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace EF_Demo3.Models
//namespace EF_Demo3.Models_Configration
{
    //public class DepartmentConfigrations : IEntityTypeConfiguration<Department>


    public class DepartmentConfigurations : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.HasKey(x => x.DepartmentId);

            builder.Property(x => x.DepartmentId)
                   .UseIdentityColumn(10, 10);

            builder.Property(x => x.Name)
                   .HasColumnType("varchar")
                   .HasMaxLength(20)
                   .HasColumnName("DepartmentName")
                   .HasDefaultValue("IT")
                   .IsRequired(false);

            builder.Property(x => x.dateofcreation)
                   .HasColumnType("date")
                   .HasDefaultValueSql("GETDATE()");

            //builder.Ignore(x => x.DepartmentId);

            //builder.HasData(
            //    new Department { DepartmentId = 10, Name = "IT", dateofcreation = DateTime.Now },
            //    new Department { DepartmentId = 20, Name = "HR", dateofcreation = DateTime.Now },
            //    new Department { DepartmentId = 30, Name = "Payroll", dateofcreation = DateTime.Now }

            //    );  

        }
    }

}
