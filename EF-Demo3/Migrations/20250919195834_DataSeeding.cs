using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EF_Demo3.Migrations
{
    /// <inheritdoc />
    public partial class DataSeeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DeptId",
                table: "Departments",
                newName: "DepartmentId");

            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "DepartmentId", "DepartmentName", "dateofcreation" },
                values: new object[,]
                {
                    { 10, "IT", new DateTime(2025, 9, 19, 22, 58, 33, 570, DateTimeKind.Local).AddTicks(4907) },
                    { 20, "HR", new DateTime(2025, 9, 19, 22, 58, 33, 570, DateTimeKind.Local).AddTicks(4957) },
                    { 30, "Payroll", new DateTime(2025, 9, 19, 22, 58, 33, 570, DateTimeKind.Local).AddTicks(4960) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 30);

            migrationBuilder.RenameColumn(
                name: "DepartmentId",
                table: "Departments",
                newName: "DeptId");
        }
    }
}
