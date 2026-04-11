using System.ComponentModel.DataAnnotations;

namespace GestionAerolinea.Model
{
    public class Aerolinea
    {
        [Key]
        public int IdAerolinea { get; set; }

        [Required(ErrorMessage = "El nombre de la aerolínea es obligatorio.")]
        public string NombreAerolinea { get; set; }

        [Required(ErrorMessage = "El país de origen es obligatorio.")]
        public string PaisOrigen { get; set; }

        [Required(ErrorMessage = "La fecha de fundación es obligatoria.")]
        public DateOnly FechaFundacion { get; set; }

        [Required(ErrorMessage = "El estado es Obligatorio")]
        public bool Activo { get; set; }
    }
}