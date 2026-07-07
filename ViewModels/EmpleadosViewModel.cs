using System.ComponentModel.DataAnnotations;

namespace BlazorApp.ViewModels
{
    public class EmpleadosViewModel
    {
        public int EmpleadoID { get; set; }

        public string EmpleadoIdView
        {
            get
            {
                return "EMP" + EmpleadoID.ToString().PadLeft(4,'0');
            }
        }

        [Required]public string NombreCompleto { get; set; }
        [Required] public string Departamento { get; set; }
        [Required] public DateTime FechaNacimiento { get; set; }
        [Required] public int Edad { get; set; }
        [Required] public string Telefono { get; set; }
    }
}
