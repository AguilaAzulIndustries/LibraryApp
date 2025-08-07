using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Models
{
    public class Biblioteca
    {
        public int Id { get; set; }

            [StringLength(100)]
            [Required(ErrorMessage = "El nombre de la biblioteca es obligatorio.")]
        public string Nombre { get; set; }
            [StringLength(100)]
            [Required(ErrorMessage = "La dirección de la biblioteca es obligatoria.")]
        public string Direccion { get; set; }

        public ICollection<Existencia> Existencias { get; set; }
    }
}
