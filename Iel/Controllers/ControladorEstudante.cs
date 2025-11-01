using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IEL.Web.Data;
using IEL.Web.Models;

namespace IEL.Web.Controllers
{
    public class EstudantesController : Controller
    {
        private readonly IELContext _context;

        public EstudantesController(IELContext context)
        {
            _context = context;
        }

        // GET: Estudantes
        // lista + busca por nome/cpf
        public async Task<IActionResult> Index(string? busca)
        {
            var query = _context.Estudantes.AsQueryable();

            if (!string.IsNullOrWhiteSpace(busca))
            {
                busca = busca.Trim();
                query = query.Where(e =>
                    e.Nome.Contains(busca) ||
                    e.CPF.Contains(busca));
            }

            var lista = await query
                .OrderBy(e => e.Nome)
                .ToListAsync();

            return View(lista);
        }

        // GET: Estudantes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var estudante = await _context.Estudantes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (estudante == null)
                return NotFound();

            return View(estudante);
        }

        // GET: Estudantes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Estudantes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Estudante estudante)
        {
            if (ModelState.IsValid)
            {
                _context.Add(estudante);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(estudante);
        }

        // GET: Estudantes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var estudante = await _context.Estudantes.FindAsync(id);
            if (estudante == null)
                return NotFound();

            return View(estudante);
        }

        // POST: Estudantes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Estudante estudante)
        {
            if (id != estudante.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(estudante);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EstudanteExists(estudante.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(estudante);
        }

        // GET: Estudantes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var estudante = await _context.Estudantes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (estudante == null)
                return NotFound();

            return View(estudante);
        }

        // POST: Estudantes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var estudante = await _context.Estudantes.FindAsync(id);
            if (estudante != null)
            {
                _context.Estudantes.Remove(estudante);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool EstudanteExists(int id)
        {
            return _context.Estudantes.Any(e => e.Id == id);
        }
    }
}