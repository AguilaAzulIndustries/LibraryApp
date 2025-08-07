using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Models
{
    public class Libro
    {
        public int Id { get; set; }
        [StringLength(100)]
        [Required(ErrorMessage = "El título del libro es obligatorio.")]
        public string Titulo { get; set; }
        [StringLength(100)]
        [Required(ErrorMessage = "El autor del libro es obligatorio.")]
        public string Autor { get; set; }


        public DateTime FechaPublicacion { get; set; }
        [StringLength(13)]
        [Required(ErrorMessage = "El ISBN del libro es obligatorio.")]
        public string ISBN { get; set; }
        
        public int CantidadCopias { get; set; }

        public DateTime FechaRegistro { get; set; }
        [StringLength(500)]
        [Required(ErrorMessage = "La descripción del libro es obligatoria.")]
        public string Descripcion { get; set; }
        [StringLength(100)]
        [Required(ErrorMessage = "La editorial del libro es obligatoria.")]
        public string Editorial { get; set; }

        [Required]
        public int? GeneroId { get; set; }
        public Genero Genero { get; set; }

        public ICollection<Existencia> Existencias { get; set; }
    }
}
