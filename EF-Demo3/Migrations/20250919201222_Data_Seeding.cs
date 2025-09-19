using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EF_Demo3.Migrations
{
    /// <inheritdoc />
    public partial class Data_Seeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 10,
                column: "dateofcreation",
                value: new DateTime(2025, 9, 19, 23, 12, 21, 975, DateTimeKind.Local).AddTicks(1745));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 20,
                column: "dateofcreation",
                value: new DateTime(2025, 9, 19, 23, 12, 21, 975, DateTimeKind.Local).AddTicks(1800));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 30,
                column: "dateofcreation",
                value: new DateTime(2025, 9, 19, 23, 12, 21, 975, DateTimeKind.Local).AddTicks(1802));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 10,
                column: "dateofcreation",
                value: new DateTime(2025, 9, 19, 22, 58, 33, 570, DateTimeKind.Local).AddTicks(4907));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 20,
                column: "dateofcreation",
                value: new DateTime(2025, 9, 19, 22, 58, 33, 570, DateTimeKind.Local).AddTicks(4957));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 30,
                column: "dateofcreation",
                value: new DateTime(2025, 9, 19, 22, 58, 33, 570, DateTimeKind.Local).AddTicks(4960));
        }
    }
}
