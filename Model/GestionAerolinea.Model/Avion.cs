///

using System.ComponentModel.DataAnnotations;

namespace GestionAerolinea.Model
{
    public class Avion
    {
        [Key]
        public int IdAvion { get; set; }

        [Required(ErrorMessage = "La matrícula es obligatoria.")]
        public string Matricula { get; set; }

        [Required(ErrorMessage = "El modelo es obligatorio.")]
        public string Modelo { get; set; }

        [Required(ErrorMessage = "La capacidad es obligatoria.")]
        [Range(1, 1000, ErrorMessage = "La capacidad debe ser entre 1 y 1000.")]
        public int Capacidad { get; set; }

        [Required(ErrorMessage = "Las horas de vuelo son obligatorias.")]
        public int HorasVuelo { get; set; }

        [Required(ErrorMessage = "El ID del Propietario es obligatorio.")]
        public int IdPropietario { get; set; }

        [Required(ErrorMessage = "El ID de la Aerolínea es obligatorio.")]
        public int IdAerolinea { get; set; }
    }
}