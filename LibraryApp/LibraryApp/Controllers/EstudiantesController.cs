using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LibraryApp.Models;

namespace LibraryApp.Controllers
{
    public class EstudiantesController : Controller
    {
        private readonly LibraryAppDBContext _context;

        public EstudiantesController(LibraryAppDBContext context)
        {
            _context = context;
        }

        // GET: Estudiantes
        //public async Task<IActionResult> Index()
        //{
        //    return View(await _context.Estudiantes.ToListAsync());
        //}
        public async Task<IActionResult> Index(string searchString)
        {
            if (_context.Estudiantes == null)
            {
                return Problem("El contexto es nulo.");
            }
            var estudiantes = _context.Estudiantes
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                estudiantes = estudiantes.Where(e => e.Nombre.Contains(searchString));
            }
            return View(await estudiantes.ToListAsync());
        }
        [HttpPost]
        public string Index(string searchString, bool notUsed)
        {
            // Aquí puedes manejar la lógica de búsqueda si es necesario
            return "From [HTTPPOST]Index:filter on " + searchString;
        }

        // GET: Estudiantes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var estudiante = await _context.Estudiantes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (estudiante == null)
            {
                return NotFound();
            }

            return View(estudiante);
        }

        private string GenerarCarnet(string apellido)
{
    // Obtener iniciales
    var palabras = apellido.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    string iniciales = new string(palabras.Take(2).Select(p => char.ToUpper(p[0])).ToArray());

    // Obtener últimos 2 dígitos del año actual
    string año = DateTime.Now.Year.ToString().Substring(2);

    // Generar número aleatorio de 4 dígitos
    Random rnd = new Random();
    string randomDigits = rnd.Next(1000, 9999).ToString();

    return $"{iniciales}{año}{randomDigits}";
}


        // GET: Estudiantes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Estudiantes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre,Apellido,Email,Telefono")] Estudiante estudiante)
        {
            // Elimina campos que no vienen del formulario pero se generan en backend
            ModelState.Remove("Prestamos");
            ModelState.Remove("Carnet");

            if (ModelState.IsValid)
            {
                estudiante.Carnet = GenerarCarnet(estudiante.Apellido);

                _context.Add(estudiante);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(estudiante);
        }


        // GET: Estudiantes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var estudiante = await _context.Estudiantes.FindAsync(id);
            if (estudiante == null)
            {
                return NotFound();
            }
            return View(estudiante);
        }

        // POST: Estudiantes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Apellido,Email,Telefono")] Estudiante estudiante)
        {
            if (id != estudiante.Id)
            {
                return NotFound();
            }

            // Elimina campos que no vienen del formulario pero se generan en backend
            ModelState.Remove("Prestamos");
            ModelState.Remove("Carnet");

            if (ModelState.IsValid)
            {
                try
                {
                    // Genera el carnet igual que en Create
                    estudiante.Carnet = GenerarCarnet(estudiante.Apellido);

                    _context.Update(estudiante);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EstudianteExists(estudiante.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(estudiante);
        }

        // GET: Estudiantes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var estudiante = await _context.Estudiantes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (estudiante == null)
            {
                return NotFound();
            }

            return View(estudiante);
        }

        // POST: Estudiantes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var estudiante = await _context.Estudiantes.FindAsync(id);
            if (estudiante != null)
            {
                _context.Estudiantes.Remove(estudiante);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EstudianteExists(int id)
        {
            return _context.Estudiantes.Any(e => e.Id == id);
        }
    }
}
