using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GDONS.Data;
using GDONS.Models;

namespace GDONS.Controllers
{
    [Authorize(Roles = "Administrateur")]
    public class DistributionController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DistributionController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Distribution
        public async Task<IActionResult> Index()
        {
            var distributions = await _context.Distributions
                .Include(d => d.Projet)
                .Include(d => d.Beneficiaire)
                .OrderByDescending(d => d.DateDistribution)
                .ToListAsync();
            return View(distributions);
        }

        // GET: Distribution/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var distribution = await _context.Distributions
                .Include(d => d.Projet)
                .Include(d => d.Beneficiaire)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (distribution == null)
            {
                return NotFound();
            }

            return View(distribution);
        }

        // GET: Distribution/Create
        public IActionResult Create()
        {
            ViewData["ProjetId"] = new SelectList(_context.Projets, "Id", "Nom");
            ViewData["BeneficiaireId"] = new SelectList(_context.Beneficiaires, "Id", "Nom");
            return View();
        }

        // POST: Distribution/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DateDistribution,Quantite,Description,Statut,ProjetId,BeneficiaireId")] Distribution distribution)
        {
            if (ModelState.IsValid)
            {
                _context.Add(distribution);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Distribution créée avec succès!";
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProjetId"] = new SelectList(_context.Projets, "Id", "Nom", distribution.ProjetId);
            ViewData["BeneficiaireId"] = new SelectList(_context.Beneficiaires, "Id", "Nom", distribution.BeneficiaireId);
            return View(distribution);
        }

        // GET: Distribution/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var distribution = await _context.Distributions.FindAsync(id);
            if (distribution == null)
            {
                return NotFound();
            }
            ViewData["ProjetId"] = new SelectList(_context.Projets, "Id", "Nom", distribution.ProjetId);
            ViewData["BeneficiaireId"] = new SelectList(_context.Beneficiaires, "Id", "Nom", distribution.BeneficiaireId);
            return View(distribution);
        }

        // POST: Distribution/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,DateDistribution,Quantite,Description,Statut,ProjetId,BeneficiaireId")] Distribution distribution)
        {
            if (id != distribution.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(distribution);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Distribution modifiée avec succès!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DistributionExists(distribution.Id))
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
            ViewData["ProjetId"] = new SelectList(_context.Projets, "Id", "Nom", distribution.ProjetId);
            ViewData["BeneficiaireId"] = new SelectList(_context.Beneficiaires, "Id", "Nom", distribution.BeneficiaireId);
            return View(distribution);
        }

        // GET: Distribution/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var distribution = await _context.Distributions
                .Include(d => d.Projet)
                .Include(d => d.Beneficiaire)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (distribution == null)
            {
                return NotFound();
            }

            return View(distribution);
        }

        // POST: Distribution/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var distribution = await _context.Distributions.FindAsync(id);
            if (distribution != null)
            {
                _context.Distributions.Remove(distribution);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Distribution supprimée avec succès!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool DistributionExists(int id)
        {
            return _context.Distributions.Any(e => e.Id == id);
        }
    }
}

