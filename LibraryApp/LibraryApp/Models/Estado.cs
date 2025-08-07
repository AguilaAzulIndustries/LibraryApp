using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Models
{
    public class Estado
    {
        public int Id { get; set; }
            [StringLength(100)]
            [Required(ErrorMessage = "El nombre del estado es obligatorio.")]
        public string Nombre { get; set; }
            [StringLength(100)]
            [Required(ErrorMessage = "La descripción del estado es obligatoria.")]
        public string Descripcion { get; set; }

        public ICollection<Existencia> Existencias { get; set; }
    }
}
