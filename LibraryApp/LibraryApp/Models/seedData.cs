using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;


namespace LibraryApp.Models
{
    public class seedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new LibraryAppDBContext(
                serviceProvider.GetRequiredService<
                    DbContextOptions<LibraryAppDBContext>>()))
            {
                if (context.Bibliotecas.Any())
                {
                    return;
                }

                // 1. Biblioteca
                var biblioteca = new Biblioteca
                {
                    Nombre = "Rafael Meza Ayau",
                    Direccion = "Soyapango, San Salvador"
                };
                context.Bibliotecas.Add(biblioteca);
                context.SaveChanges();

                // 2. Géneros
                var generos = new[]
                {
                    new Genero { Nombre = "Ingeniería" },
                    new Genero { Nombre = "Ciencias Sociales" },
                    new Genero { Nombre = "Literatura" },
                    new Genero { Nombre = "Ciencias Exactas" },
                    new Genero { Nombre = "Administración" }
                };
                context.Generos.AddRange(generos);
                context.SaveChanges();

                // 3. Estados
                var estadoDisponible = new Estado
                {
                    Nombre = "Disponible",
                    Descripcion = "Ejemplar disponible para préstamo"
                };
                var estadoPrestado = new Estado
                {
                    Nombre = "Prestado",
                    Descripcion = "Ejemplar actualmente prestado"
                };
                context.Estados.AddRange(estadoDisponible, estadoPrestado);
                context.SaveChanges();

                // Función utilitaria para generar el carnet
                string GenerarCarnet(string apellidos, int anioIngreso)
                {
                    var iniciales = string.Concat(
                        apellidos
                            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                            .Select(a => a[0])
                    ).ToLower();

                    var anio = (anioIngreso % 100).ToString("D2");
                    var random = new Random();
                    var corr = random.Next(1000, 10000); // 4 dígitos aleatorios

                    return $"{iniciales}{anio}{corr}";
                }

                // 4. Estudiantes
                var apellidoEstudiante = "Pérez"; // O "Castellanos Romero"
                var anioIngreso = 2022;

                var estudiante = new Estudiante
                {
                    Nombre = "Juan",
                    Apellido = apellidoEstudiante,
                    Email = "juan.perez@udb.edu.sv",
                    Telefono = "77778888",
                    Carnet = GenerarCarnet(apellidoEstudiante, anioIngreso)
                };
                context.Estudiantes.Add(estudiante);
                context.SaveChanges();

                // 5. Moras
                var mora = new Mora
                {
                    Descripcion = "Mora por retraso",
                    tipoMora = "Retraso",
                    FechaRegistro = DateTime.Now,
                    FechaVencimiento = DateTime.Now.AddDays(7),
                    CantidadDias = 3,
                    MontoPagado = 0
                };
                context.Moras.Add(mora);
                context.SaveChanges();

                // 6. Libros (10 reales del catálogo UDB)
                var libros = new[]
                {
                    new Libro { Titulo = "Cálculo de una variable", Autor = "James Stewart", FechaPublicacion = new DateTime(2013, 1, 1), ISBN = "9786071509634", CantidadCopias = 2, FechaRegistro = DateTime.Now, Descripcion = "Libro de cálculo diferencial e integral.", Editorial = "Cengage Learning", GeneroId = generos[3].Id },
                    new Libro { Titulo = "Física universitaria", Autor = "Hugh D. Young, Roger A. Freedman", FechaPublicacion = new DateTime(2014, 1, 1), ISBN = "9786073224122", CantidadCopias = 2, FechaRegistro = DateTime.Now, Descripcion = "Física general para ingenieros.", Editorial = "Pearson", GeneroId = generos[3].Id },
                    new Libro { Titulo = "Fundamentos de programación", Autor = "Luis Joyanes Aguilar", FechaPublicacion = new DateTime(2015, 1, 1), ISBN = "9786074817446", CantidadCopias = 2, FechaRegistro = DateTime.Now, Descripcion = "Introducción a la programación.", Editorial = "McGraw-Hill", GeneroId = generos[0].Id },
                    new Libro { Titulo = "Administración: una perspectiva global y empresarial", Autor = "Harold Koontz, Heinz Weihrich", FechaPublicacion = new DateTime(2012, 1, 1), ISBN = "9786071505070", CantidadCopias = 1, FechaRegistro = DateTime.Now, Descripcion = "Libro de administración moderna.", Editorial = "McGraw-Hill", GeneroId = generos[4].Id },
                    new Libro { Titulo = "Contabilidad financiera", Autor = "Gerardo Guajardo Cantú", FechaPublicacion = new DateTime(2016, 1, 1), ISBN = "9786071512788", CantidadCopias = 1, FechaRegistro = DateTime.Now, Descripcion = "Principios de contabilidad.", Editorial = "McGraw-Hill", GeneroId = generos[4].Id },
                    new Libro { Titulo = "Introducción a la ingeniería", Autor = "Paul H. Wright", FechaPublicacion = new DateTime(2002, 1, 1), ISBN = "9789681855032", CantidadCopias = 1, FechaRegistro = DateTime.Now, Descripcion = "Conceptos básicos de ingeniería.", Editorial = "Limusa", GeneroId = generos[0].Id },
                    new Libro { Titulo = "El ingenioso hidalgo Don Quijote de la Mancha", Autor = "Miguel de Cervantes Saavedra", FechaPublicacion = new DateTime(2005, 1, 1), ISBN = "9788420412149", CantidadCopias = 1, FechaRegistro = DateTime.Now, Descripcion = "Obra cumbre de la literatura española.", Editorial = "Alfaguara", GeneroId = generos[2].Id },
                    new Libro { Titulo = "Psicología general", Autor = "Dennis Coon, John O. Mitterer", FechaPublicacion = new DateTime(2010, 1, 1), ISBN = "9786074817446", CantidadCopias = 1, FechaRegistro = DateTime.Now, Descripcion = "Bases de psicología.", Editorial = "Cengage Learning", GeneroId = generos[1].Id },
                    new Libro { Titulo = "Historia de El Salvador", Autor = "Pedro Escalante Arce", FechaPublicacion = new DateTime(1990, 1, 1), ISBN = "9789992301234", CantidadCopias = 1, FechaRegistro = DateTime.Now, Descripcion = "Historia nacional.", Editorial = "UCA Editores", GeneroId = generos[1].Id },
                    new Libro { Titulo = "Metodología de la investigación", Autor = "Roberto Hernández Sampieri", FechaPublicacion = new DateTime(2014, 1, 1), ISBN = "9786071511972", CantidadCopias = 1, FechaRegistro = DateTime.Now, Descripcion = "Métodos de investigación científica.", Editorial = "McGraw-Hill", GeneroId = generos[1].Id }
                };
                context.Libros.AddRange(libros);
                context.SaveChanges();

                // 7. Existencias (asociar cada libro a la biblioteca)
                int codigo = 3000;
                foreach (var libro in libros)
                {
                    context.Existencias.Add(new Existencia
                    {
                        CodigoBarras = $"UDB-{codigo++}",
                        Coleccion = "General",
                        Signatura = $"SIG-{libro.Id}",
                        FechaRegistro = DateTime.Now,
                        BibliotecaId = biblioteca.Id,
                        LibroId = libro.Id,
                        estadoId = estadoDisponible.Id // Estado inicial: Disponible
                    });
                }
                context.SaveChanges();

                // 8. Préstamos (ejemplo de préstamo con mora)
                var existenciaEjemplo = context.Existencias.First();
                var prestamo = new Prestamo
                {
                    EstudianteId = estudiante.Id,
                    ExistenciaId = existenciaEjemplo.Id,
                    FechaPrestamo = DateTime.Now,
                    FechaDevolucion = DateTime.Now.AddDays(2),
                    FechaRegistro = DateTime.Now.AddDays(2),
                    MoraId = mora.Id
                };
                context.Prestamos.Add(prestamo);
                context.SaveChanges();
            }
        }
    }
}
