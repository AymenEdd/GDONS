using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GDONS.Data;
using GDONS.Models;
using Microsoft.AspNetCore.Identity;

namespace GDONS.Controllers
{
    [Authorize(Roles = "Donateur,Administrateur")]
    public class DonateurController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DonateurController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Donateur/Index - Affiche "Mes Dons" pour les donateurs, liste complète pour les admins
        public async Task<IActionResult> Index(string searchString)
        {
            // Si c'est un donateur (pas admin), afficher ses propres dons
            if (User.IsInRole("Donateur") && !User.IsInRole("Administrateur"))
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    return RedirectToAction("Login", "Account");
                }

                // Trouver le donateur associé à cet utilisateur via l'email
                var donateurConnecte = await _context.Donateurs
                    .Include(d => d.Dons)
                        .ThenInclude(don => don.Projet)
                    .Include(d => d.Dons)
                        .ThenInclude(don => don.Categorie)
                    .Where(d => d.Email == user.Email)
                    .ToListAsync();

                if (!donateurConnecte.Any())
                {
                    TempData["ErrorMessage"] = "Aucun profil donateur trouvé pour votre compte.";
                }

                return View(donateurConnecte);
            }

            // Pour les administrateurs : afficher la liste complète avec recherche
            var donateurs = _context.Donateurs
                .Include(d => d.Dons)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                donateurs = donateurs.Where(d => d.Nom.Contains(searchString) 
                    || d.Prenom.Contains(searchString)
                    || d.Email!.Contains(searchString));
            }

            ViewBag.SearchString = searchString;
            ViewBag.IsAdmin = true;
            return View(await donateurs.OrderBy(d => d.Nom).ToListAsync());
        }

        // GET: Donateur/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var donateur = await _context.Donateurs
                .Include(d => d.Dons)
                .ThenInclude(d => d.Categorie)
                .Include(d => d.Dons)
                .ThenInclude(d => d.Projet)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (donateur == null)
            {
                return NotFound();
            }

            // Si c'est un donateur (pas admin), vérifier qu'il consulte ses propres données
            if (User.IsInRole("Donateur") && !User.IsInRole("Administrateur"))
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null || donateur.Email != user.Email)
                {
                    TempData["ErrorMessage"] = "Vous ne pouvez consulter que vos propres informations.";
                    return RedirectToAction(nameof(Index));
                }
            }

            return View(donateur);
        }

        // GET: Donateur/Create
        [Authorize(Roles = "Administrateur")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Donateur/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrateur")]
        public async Task<IActionResult> Create([Bind("Nom,Prenom,Email,Telephone,Adresse,Ville,CodePostal,DateInscription")] Donateur donateur)
        {
            if (ModelState.IsValid)
            {
                _context.Add(donateur);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Donateur créé avec succès!";
                return RedirectToAction(nameof(Index));
            }
            return View(donateur);
        }

        // GET: Donateur/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var donateur = await _context.Donateurs.FindAsync(id);
            if (donateur == null)
            {
                return NotFound();
            }

            // Si c'est un donateur (pas admin), vérifier qu'il modifie ses propres données
            if (User.IsInRole("Donateur") && !User.IsInRole("Administrateur"))
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null || donateur.Email != user.Email)
                {
                    TempData["ErrorMessage"] = "Vous ne pouvez modifier que vos propres informations.";
                    return RedirectToAction(nameof(Index));
                }
            }

            return View(donateur);
        }

        // POST: Donateur/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nom,Prenom,Email,Telephone,Adresse,Ville,CodePostal,DateInscription")] Donateur donateur)
        {
            if (id != donateur.Id)
            {
                return NotFound();
            }

            // Si c'est un donateur (pas admin), vérifier qu'il modifie ses propres données
            if (User.IsInRole("Donateur") && !User.IsInRole("Administrateur"))
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null || donateur.Email != user.Email)
                {
                    TempData["ErrorMessage"] = "Vous ne pouvez modifier que vos propres informations.";
                    return RedirectToAction(nameof(Index));
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(donateur);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Profil modifié avec succès!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DonateurExists(donateur.Id))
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
            return View(donateur);
        }

        // GET: Donateur/Delete/5
        [Authorize(Roles = "Administrateur")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var donateur = await _context.Donateurs
                .Include(d => d.Dons)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (donateur == null)
            {
                return NotFound();
            }

            return View(donateur);
        }

        // POST: Donateur/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrateur")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var donateur = await _context.Donateurs.FindAsync(id);
            if (donateur != null)
            {
                _context.Donateurs.Remove(donateur);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Donateur supprimé avec succès!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool DonateurExists(int id)
        {
            return _context.Donateurs.Any(e => e.Id == id);
        }
    }
}