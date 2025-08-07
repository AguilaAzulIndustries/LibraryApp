using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Models
{
    public class Estudiante
    {
        public int Id { get; set; }

        [StringLength(100)]
        [Required(ErrorMessage = "El nombre del estudiante es obligatorio.")]
        public string Nombre { get; set; }

        [StringLength(100)]
        [Required(ErrorMessage = "El apellido del estudiante es obligatorio.")]
        public string Apellido { get; set; }

        [StringLength(100)]
        [Required(ErrorMessage = "El email del estudiante es obligatorio.")]
        [EmailAddress(ErrorMessage = "El email no tiene un formato válido.")]
        public string Email { get; set; }

        [StringLength(9)]
        [Required(ErrorMessage = "El teléfono del estudiante es obligatorio.")]
        [RegularExpression(@"^[267]\d{3}-\d{4}$", ErrorMessage = "El teléfono debe tener el formato xxxx-xxxx y comenzar con 2, 6 o 7.")]
        public string Telefono { get; set; }

        [StringLength(10)]
        [Required(ErrorMessage = "El carnet del estudiante es obligatorio.")]
        public string Carnet { get; set; }

        public ICollection<Prestamo> Prestamos { get; set; }
    }
}
