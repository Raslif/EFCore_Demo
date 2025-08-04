using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EFCore_Demo.Migrations
{
    /// <inheritdoc />
    public partial class SeedEmployeeData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "EmployeesTest",
                columns: new[] { "EmployeeID", "Department", "FirstName", "Gender", "JoiningDate", "LastName", "Salary" },
                values: new object[,]
                {
                    { 1, "HR", "Alice", "Female", new DateTime(2022, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Johnson", 75000.50m },
                    { 2, "IT", "Bob", "Male", new DateTime(2021, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Smith", 82000.00m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "EmployeesTest",
                keyColumn: "EmployeeID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "EmployeesTest",
                keyColumn: "EmployeeID",
                keyValue: 2);
        }
    }
}
