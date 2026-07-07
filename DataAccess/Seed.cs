using BlazorApp.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp.DataAccess
{
    //Esto es para generar datos fake
    public static class Seed
    {
        public static void GenerateFakeData(this ModelBuilder modelBuilder)
        {
            var empleado = new[]
            {
                new Empleado
                {
                    EmpleadoID = 1,
                    NombreCompleto = "Julio Alberto",
                    Departamento = "Sistemas",
                    Edad = 29,
                    FechaNacimiento = new DateTime(1997, 01,01), //DateTime.Now,
                    Telefono = "1231231230"
                },
                new Empleado
                {
                    EmpleadoID = 2,
                    NombreCompleto = "Edwin",
                    Departamento = "Sistemas",
                    Edad = 31,
                    FechaNacimiento = new DateTime(1998, 01,01), //DateTime.Now,
                    Telefono = "1231231230"
                },
            };

            foreach(var emp in empleado)
            {
                modelBuilder.Entity<Empleado>().HasData(emp);
            }
        }
    }
}
