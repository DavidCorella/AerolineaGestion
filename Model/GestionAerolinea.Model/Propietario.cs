using System.ComponentModel.DataAnnotations;

namespace GestionAerolinea.Model
{
    public class Propietario
    {
        [Key]
        public int IdPropietario { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string NombreCompleto { get; set; }

        [Required(ErrorMessage = "El tipo de persona es obligatorio")]
        public string TipoPersona { get; set; }

        [Required(ErrorMessage = "La cédula es obligatoria")]
        public string Cedula { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        public string Telefono { get; set; }
    }
}