using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BlazorApp.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Empleados",
                columns: new[] { "EmpleadoID", "Departamento", "Edad", "FechaNacimiento", "NombreCompleto", "Telefono" },
                values: new object[,]
                {
                    { 1, "Sistemas", 29, new DateTime(1997, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Julio Alberto", "1231231230" },
                    { 2, "Sistemas", 31, new DateTime(1998, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Edwin", "1231231230" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Empleados",
                keyColumn: "EmpleadoID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Empleados",
                keyColumn: "EmpleadoID",
                keyValue: 2);
        }
    }
}
