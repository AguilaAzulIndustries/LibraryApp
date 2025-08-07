using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Models
{
    public class Prestamo
    {
        public int Id { get; set; }

        public DateTime FechaPrestamo { get; set; }

        // Se calcula automáticamente al asignar FechaPrestamo
        public DateTime FechaDevolucion { get; set; }

        // Esta se asigna cuando el préstamo es devuelto
        public DateTime? FechaRegistro { get; set; }

        public int? EstudianteId { get; set; }
        public Estudiante Estudiante { get; set; }
        public int? ExistenciaId { get; set; }
        public Existencia Existencia { get; set; }
        public int? MoraId { get; set; }
        public Mora Mora { get; set; }
    }

}
