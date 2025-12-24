using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GDONS.Data;
using GDONS.Models;
using Microsoft.AspNetCore.Identity;

namespace GDONS.Controllers
{
    [Authorize]
    public class DonController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DonController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Don
        [AllowAnonymous]
        public async Task<IActionResult> Index(string searchString, string statutFilter)
        {
            var user = await _userManager.GetUserAsync(User);
            var dons = _context.Dons
                .Include(d => d.Donateur)
                .Include(d => d.Categorie)
                .Include(d => d.Projet)
                .AsQueryable();

            // Si c'est un donateur, ne montrer que ses dons
            if (User.IsInRole("Donateur") && user?.DonateurId.HasValue == true)
            {
                dons = dons.Where(d => d.DonateurId == user.DonateurId);
            }

            if (!string.IsNullOrEmpty(searchString))
            {
                dons = dons.Where(d => d.Donateur!.Nom.Contains(searchString) 
                    || d.Donateur!.Prenom.Contains(searchString)
                    || d.Description!.Contains(searchString));
            }

            if (!string.IsNullOrEmpty(statutFilter))
            {
                dons = dons.Where(d => d.Statut == statutFilter);
            }

            ViewBag.StatutFilter = new SelectList(new[] { "En attente", "Approuvé", "Rejeté", "Terminé" });
            ViewBag.SearchString = searchString;

            return View(await dons.OrderByDescending(d => d.DateDon).ToListAsync());
        }

        // GET: Don/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var don = await _context.Dons
                .Include(d => d.Donateur)
                .Include(d => d.Categorie)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (don == null)
            {
                return NotFound();
            }

            return View(don);
        }

        // GET: Don/Create
        [Authorize(Roles = "Donateur,Administrateur")]
        public async Task<IActionResult> Create(int? projetId = null)
        {
            var user = await _userManager.GetUserAsync(User);
            
            if (User.IsInRole("Donateur") && user?.DonateurId.HasValue == true)
            {
                ViewData["DonateurId"] = new SelectList(
                    _context.Donateurs.Where(d => d.Id == user.DonateurId), 
                    "Id", "NomComplet", user.DonateurId);
            }
            else
            {
                ViewData["DonateurId"] = new SelectList(_context.Donateurs.OrderBy(d => d.Nom), "Id", "NomComplet");
            }
            
            ViewData["CategorieId"] = new SelectList(_context.Categories, "Id", "Nom");
            ViewData["ProjetId"] = new SelectList(_context.Projets.Where(p => p.Statut == "En cours"), "Id", "Nom", projetId);
            return View();
        }

        // POST: Don/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Donateur,Administrateur")]
        public async Task<IActionResult> Create([Bind("Montant,DateDon,TypeDon,Description,Statut,DonateurId,CategorieId,ProjetId,ModePaiement")] Don don)
        {
            if (ModelState.IsValid)
            {
                _context.Add(don);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Don créé avec succès!";
                return RedirectToAction(nameof(Index));
            }
            var user = await _userManager.GetUserAsync(User);
            if (User.IsInRole("Donateur") && user?.DonateurId.HasValue == true)
            {
                ViewData["DonateurId"] = new SelectList(
                    _context.Donateurs.Where(d => d.Id == user.DonateurId), 
                    "Id", "NomComplet", don.DonateurId);
            }
            else
            {
                ViewData["DonateurId"] = new SelectList(_context.Donateurs.OrderBy(d => d.Nom), "Id", "NomComplet", don.DonateurId);
            }
            ViewData["CategorieId"] = new SelectList(_context.Categories, "Id", "Nom", don.CategorieId);
            ViewData["ProjetId"] = new SelectList(_context.Projets.Where(p => p.Statut == "En cours"), "Id", "Nom", don.ProjetId);
            return View(don);
        }

        // GET: Don/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var don = await _context.Dons.FindAsync(id);
            if (don == null)
            {
                return NotFound();
            }
            var user = await _userManager.GetUserAsync(User);
            if (User.IsInRole("Donateur") && user?.DonateurId.HasValue == true)
            {
                ViewData["DonateurId"] = new SelectList(
                    _context.Donateurs.Where(d => d.Id == user.DonateurId), 
                    "Id", "NomComplet", don.DonateurId);
            }
            else
            {
                ViewData["DonateurId"] = new SelectList(_context.Donateurs.OrderBy(d => d.Nom), "Id", "NomComplet", don.DonateurId);
            }
            ViewData["CategorieId"] = new SelectList(_context.Categories, "Id", "Nom", don.CategorieId);
            ViewData["ProjetId"] = new SelectList(_context.Projets, "Id", "Nom", don.ProjetId);
            return View(don);
        }

        // POST: Don/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Montant,DateDon,TypeDon,Description,Statut,DonateurId,CategorieId,ProjetId,ModePaiement")] Don don)
        {
            if (id != don.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(don);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Don modifié avec succès!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DonExists(don.Id))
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
            var user = await _userManager.GetUserAsync(User);
            if (User.IsInRole("Donateur") && user?.DonateurId.HasValue == true)
            {
                ViewData["DonateurId"] = new SelectList(
                    _context.Donateurs.Where(d => d.Id == user.DonateurId), 
                    "Id", "NomComplet", don.DonateurId);
            }
            else
            {
                ViewData["DonateurId"] = new SelectList(_context.Donateurs.OrderBy(d => d.Nom), "Id", "NomComplet", don.DonateurId);
            }
            ViewData["CategorieId"] = new SelectList(_context.Categories, "Id", "Nom", don.CategorieId);
            ViewData["ProjetId"] = new SelectList(_context.Projets.Where(p => p.Statut == "En cours"), "Id", "Nom", don.ProjetId);
            return View(don);
        }

        // GET: Don/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var don = await _context.Dons
                .Include(d => d.Donateur)
                .Include(d => d.Categorie)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (don == null)
            {
                return NotFound();
            }

            return View(don);
        }

        // POST: Don/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var don = await _context.Dons.FindAsync(id);
            if (don != null)
            {
                _context.Dons.Remove(don);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Don supprimé avec succès!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool DonExists(int id)
        {
            return _context.Dons.Any(e => e.Id == id);
        }
    }
}

