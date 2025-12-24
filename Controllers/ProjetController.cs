using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GDONS.Data;
using GDONS.Models;

namespace GDONS.Controllers
{
    [Authorize]
    public class ProjetController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProjetController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Projet
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var projets = await _context.Projets
                .Include(p => p.Dons)
                .OrderByDescending(p => p.DateDebut)
                .ToListAsync();
            return View(projets);
        }

        // GET: Projet/Details/5
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var projet = await _context.Projets
                .Include(p => p.Dons)
                .ThenInclude(d => d.Donateur)
                .Include(p => p.Distributions)
                .ThenInclude(d => d.Beneficiaire)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (projet == null)
            {
                return NotFound();
            }

            return View(projet);
        }

        // GET: Projet/Create
        [Authorize(Roles = "Administrateur")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Projet/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrateur")]
        public async Task<IActionResult> Create([Bind("Nom,Description,Budget,DateDebut,DateFin,Statut")] Projet projet)
        {
            if (ModelState.IsValid)
            {
                _context.Add(projet);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Projet créé avec succès!";
                return RedirectToAction(nameof(Index));
            }
            return View(projet);
        }

        // GET: Projet/Edit/5
        [Authorize(Roles = "Administrateur")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var projet = await _context.Projets.FindAsync(id);
            if (projet == null)
            {
                return NotFound();
            }
            return View(projet);
        }

        // POST: Projet/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrateur")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nom,Description,Budget,DateDebut,DateFin,Statut")] Projet projet)
        {
            if (id != projet.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(projet);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Projet modifié avec succès!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProjetExists(projet.Id))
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
            return View(projet);
        }

        // GET: Projet/Delete/5
        [Authorize(Roles = "Administrateur")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var projet = await _context.Projets
                .Include(p => p.Dons)
                .Include(p => p.Distributions)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (projet == null)
            {
                return NotFound();
            }

            return View(projet);
        }

        // POST: Projet/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrateur")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var projet = await _context.Projets.FindAsync(id);
            if (projet != null)
            {
                _context.Projets.Remove(projet);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Projet supprimé avec succès!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ProjetExists(int id)
        {
            return _context.Projets.Any(e => e.Id == id);
        }
    }
}

