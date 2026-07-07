namespace BlazorApp.DataAccess.Entities
{
    public class Empleado
    {
        public int EmpleadoID { get; set; }
        public string NombreCompleto { get; set; }
        public string Departamento { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public int Edad { get; set; }
        public string Telefono { get; set; }

    }
}
