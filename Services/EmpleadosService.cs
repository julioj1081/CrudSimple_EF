using Azure;
using BlazorApp.DataAccess;
using BlazorApp.DataAccess.Entities;
using BlazorApp.ViewModels;
using ClosedXML.Excel;
using EFCore.BulkExtensions;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp.Services
{
    public class EmpleadosService
    {
        //Agregar esto
        private readonly AppDBContext dbContext;
        public EmpleadosService(AppDBContext dbcontext)
        {
            this.dbContext = dbcontext;
        }

        //Agregamos el modelo async
        public async Task<List<EmpleadosViewModel>> GetEmpleados()
        {
            return await dbContext.Empleados.OrderByDescending(x => x.EmpleadoID)
                .Select(x => new EmpleadosViewModel
                {
                    NombreCompleto = x.NombreCompleto,
                    EmpleadoID = x.EmpleadoID,
                    Departamento = x.Departamento,
                    Edad = x.Edad,
                    FechaNacimiento = x.FechaNacimiento,
                    Telefono = x.Telefono,
                }).ToListAsync();
        }

        public async Task<bool> CrearEmpleado(EmpleadosViewModel model)
        {
            try
            {
                Empleado empleado = new Empleado()
                {
                    Edad = model.Edad,
                    Telefono = model.Telefono,
                    Departamento = model.Departamento,
                    EmpleadoID = model.EmpleadoID,
                    FechaNacimiento = model.FechaNacimiento,
                    NombreCompleto = model.NombreCompleto
                };
                await dbContext.Empleados.AddAsync(empleado);
                var result = await dbContext.SaveChangesAsync();

                return result > 0;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<EmpleadosViewModel> BuscarEmpleado(int empleadoid)
        {
            var response = await dbContext.Empleados.FindAsync(empleadoid);
            if (response == null) return null;
            else
            {
                EmpleadosViewModel model = new EmpleadosViewModel()
                {
                    Departamento = response.Departamento,
                    Edad = response.Edad,
                    EmpleadoID = response.EmpleadoID,
                    FechaNacimiento = response.FechaNacimiento,
                    NombreCompleto = response.NombreCompleto,
                    Telefono = response.Telefono
                };
                return model;
            }
        }

        public async Task<bool> ModificarEmpleado(EmpleadosViewModel model)
        {
            try
            {
                var empleado = dbContext.Empleados.Find(model.EmpleadoID);

                if (empleado == null)
                    return false;

                empleado.NombreCompleto = model.NombreCompleto;
                empleado.Edad = model.Edad;
                empleado.Departamento = model.Departamento;
                empleado.Telefono = model.Telefono;
                empleado.FechaNacimiento = model.FechaNacimiento;

                var result = await dbContext.SaveChangesAsync();

                return result > 0;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> EliminarEmpleado(int empleadoid)
        {
            var model = dbContext.Empleados.Find(empleadoid);
            if (model == null) return false;
            else
            {
                dbContext.Empleados.Remove(model);
                var result = await dbContext.SaveChangesAsync();
                return result > 0;
            }
        }

        public async Task<bool> ImportarEmpleados(List<EmpleadosViewModel> empleados){
            try
            {
                List<Empleado> empleadoModel = new List<Empleado>();
                foreach (var model in empleados)
                {
                    Empleado empleado = new Empleado { 
                        NombreCompleto = model.NombreCompleto,
                        Departamento = model.Departamento,
                        Edad = model.Edad,
                        FechaNacimiento = model.FechaNacimiento,
                        Telefono = model.Telefono,
                    };

                    empleadoModel.Add(empleado);
                }

                await dbContext.BulkInsertAsync(empleadoModel);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public async Task<Byte[]> ExportExcel()
        {
            var data = await GetEmpleados();
            using(var workbook = new XLWorkbook())
            {
                var woorksheet = workbook.Worksheets.Add("Empleados");
                //Headers
                woorksheet.Cell(1, 1).Value = "NoEmpleado";
                woorksheet.Cell(1, 2).Value = "Nombre";
                woorksheet.Cell(1, 3).Value = "Edad";
                woorksheet.Cell(1, 4).Value = "Departamento";
                woorksheet.Cell(1, 5).Value = "Telefono";
                woorksheet.Cell(1, 6).Value = "Fecha de cumpleaños";

                //Contenido
                for (var i = 0; i < data.Count; i++)
                {
                    woorksheet.Cell(i + 2, 1).Value = data[i].EmpleadoID;
                    woorksheet.Cell(i + 2, 2).Value = data[i].NombreCompleto;
                    woorksheet.Cell(i + 2, 3).Value = data[i].Edad;
                    woorksheet.Cell(i + 2, 4).Value = data[i].Departamento;
                    woorksheet.Cell(i + 2, 5).Value = data[i].Telefono;
                    woorksheet.Cell(i + 2, 6).Value = data[i].FechaNacimiento;
                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
            }
        }
    }
}
