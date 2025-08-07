using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Models
{
    public class Mora
    {
        public int Id { get; set; }

        public DateTime FechaRegistro { get; set; }
        public DateTime FechaVencimiento { get; set; }

        [StringLength(100)]
        [Required(ErrorMessage = "El tipo de mora es obligatorio.")]
        public string tipoMora { get; set; }

        [StringLength(100)]
        [Required(ErrorMessage = "La descripción de la mora es obligatoria.")]
        public string Descripcion { get; set; }

        private int _cantidadDias;
        public int CantidadDias
        {
            get => _cantidadDias;
            set
            {
                _cantidadDias = value;
                Monto = _cantidadDias * 0.25m;
            }
        }

        // Esta propiedad se guarda en la base de datos
        public decimal Monto { get; private set; }

        [Required(ErrorMessage = "El monto pagado es obligatorio.")]
        public decimal MontoPagado { get; set; }

        public ICollection<Prestamo> Prestamos { get; set; }
    }
}