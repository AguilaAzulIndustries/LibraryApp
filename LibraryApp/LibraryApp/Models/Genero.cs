using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Models
{
    public class Genero
    {
        public int Id { get; set; }
        [StringLength(100)]
        [Required(ErrorMessage = "El nombre del género es obligatorio.")]
        public string Nombre { get; set; }

        public ICollection<Libro> Libros { get; set; }
    }
}
