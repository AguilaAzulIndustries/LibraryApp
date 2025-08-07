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
    public class BibliotecaController : Controller
    {
        private readonly LibraryAppDBContext _context;

        public BibliotecaController(LibraryAppDBContext context)
        {
            _context = context;
        }

        // GET: Biblioteca
        //public async Task<IActionResult> Index()
        //{
        //    return View(await _context.Bibliotecas.ToListAsync());
        //}

        public async Task<IActionResult> Index(string searchString)
        {
            if (_context.Bibliotecas == null)
            {
                return Problem("El contexto es nulo.");
            }
            var Biblioteca = _context.Bibliotecas
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                Biblioteca = Biblioteca.Where(e => e.Nombre.Contains(searchString));
            }
            return View(await Biblioteca.ToListAsync());
        }
        [HttpPost]
        public string Index(string searchString, bool notUsed)
        {
            // Aquí puedes manejar la lógica de búsqueda si es necesario
            return "From [HTTPPOST]Index:filter on " + searchString;
        }

        // GET: Biblioteca/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var biblioteca = await _context.Bibliotecas
                .FirstOrDefaultAsync(m => m.Id == id);
            if (biblioteca == null)
            {
                return NotFound();
            }

            return View(biblioteca);
        }

        // GET: Biblioteca/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Biblioteca/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre,Direccion")] Biblioteca biblioteca)
        {
            ModelState.Remove("Existencias"); // Remove the navigation property to avoid overposting
            if (ModelState.IsValid)
            {
                _context.Add(biblioteca);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(biblioteca);
        }

        // GET: Biblioteca/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var biblioteca = await _context.Bibliotecas.FindAsync(id);
            if (biblioteca == null)
            {
                return NotFound();
            }
            return View(biblioteca);
        }

        // POST: Biblioteca/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Direccion")] Biblioteca biblioteca)
        {
            ModelState.Remove("Existencias"); // Remove the navigation property to avoid overposting
            if (id != biblioteca.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(biblioteca);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BibliotecaExists(biblioteca.Id))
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
            return View(biblioteca);
        }

        // GET: Biblioteca/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var biblioteca = await _context.Bibliotecas
                .FirstOrDefaultAsync(m => m.Id == id);
            if (biblioteca == null)
            {
                return NotFound();
            }

            return View(biblioteca);
        }

        // POST: Biblioteca/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var biblioteca = await _context.Bibliotecas
                .Include(b => b.Existencias) // incluir relaciones si hay
                .FirstOrDefaultAsync(b => b.Id == id);

            if (biblioteca == null)
            {
                return NotFound();
            }

            try
            {
                // Eliminar primero las existencias relacionadas (si existen)
                if (biblioteca.Existencias?.Any() == true)
                {
                    _context.Existencias.RemoveRange(biblioteca.Existencias);
                }

                _context.Bibliotecas.Remove(biblioteca);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                // Aquí capturas el error que lanza EF al guardar los cambios
                ModelState.AddModelError("", "No se puede eliminar esta biblioteca porque tiene elementos relacionados.");
                return View("Delete", biblioteca); // Regresa a la vista Delete con el error
            }
        }


        private bool BibliotecaExists(int id)
        {
            return _context.Bibliotecas.Any(e => e.Id == id);
        }
    }
}
