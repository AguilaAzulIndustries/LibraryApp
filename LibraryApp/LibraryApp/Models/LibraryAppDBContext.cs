using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Models
{
    public class LibraryAppDBContext : DbContext
    {
        public LibraryAppDBContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Biblioteca> Bibliotecas { get; set; }
        public DbSet<Estado> Estados { get; set; }
        public DbSet<Estudiante> Estudiantes { get; set; }
       public DbSet<Existencia> Existencias { get; set; }
        public DbSet<Genero> Generos { get; set; }
        public DbSet<Libro> Libros { get; set; }
        public DbSet<Mora> Moras { get; set; }
        public DbSet<Prestamo> Prestamos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Mora>()
                .Property(m => m.Monto)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Mora>()
                .Property(m => m.MontoPagado)
                .HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Existencia>()
        .HasOne(e => e.Biblioteca)
        .WithMany(b => b.Existencias)
        .HasForeignKey(e => e.BibliotecaId)
        .OnDelete(DeleteBehavior.Cascade); // <- clave
            // ...otras configuraciones
        }
    }
}