using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Models
{
    public class Existencia
    {
        public int Id { get; set; }
            [StringLength(100)]
            [Required(ErrorMessage = "El código de barras es obligatorio.")]
        public string CodigoBarras { get; set; }
            [StringLength(100)]
            [Required(ErrorMessage = "La colección es obligatoria.")]
        public string Coleccion { get; set; }
            [StringLength(100)]
            [Required(ErrorMessage = "La signatura es obligatoria.")]
        public string Signatura { get; set; }


        public DateTime FechaRegistro { get; set; }

        public int? BibliotecaId { get; set; }
        public Biblioteca Biblioteca { get; set; }

        public int? LibroId { get; set; }
        public Libro Libro { get; set; }

        public int? estadoId { get; set; }
        public Estado Estado { get; set; }
    }
}
