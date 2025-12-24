using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GDONS.Data;
using GDONS.Models;
using Microsoft.AspNetCore.Identity;

namespace GDONS.Controllers
{
    [Authorize(Roles = "Beneficiaire,Administrateur")]
    public class BeneficiaireController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public BeneficiaireController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Beneficiaire
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            // Si c'est un bénéficiaire, ne montrer que ses distributions
            if (User.IsInRole("Beneficiaire") && user.BeneficiaireId.HasValue)
            {
                var beneficiaire = await _context.Beneficiaires
                    .Include(b => b.Distributions)
                    .ThenInclude(d => d.Projet)
                    .FirstOrDefaultAsync(b => b.Id == user.BeneficiaireId);

                if (beneficiaire == null)
                {
                    return NotFound();
                }

                ViewBag.Beneficiaire = beneficiaire;
                return View("MesDistributions", beneficiaire.Distributions);
            }

            // Si c'est un administrateur, montrer tous les bénéficiaires
            var beneficiaires = await _context.Beneficiaires
                .Include(b => b.Distributions)
                .OrderBy(b => b.Nom)
                .ToListAsync();

            return View(beneficiaires);
        }

        // GET: Beneficiaire/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var beneficiaire = await _context.Beneficiaires
                .Include(b => b.Distributions)
                .ThenInclude(d => d.Projet)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (beneficiaire == null)
            {
                return NotFound();
            }

            return View(beneficiaire);
        }

        // GET: Beneficiaire/Create
        [Authorize(Roles = "Administrateur")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Beneficiaire/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrateur")]
        public async Task<IActionResult> Create([Bind("Nom,Adresse,Ville,CodePostal,Telephone,Email,DateInscription")] Beneficiaire beneficiaire)
        {
            if (ModelState.IsValid)
            {
                _context.Add(beneficiaire);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Bénéficiaire créé avec succès!";
                return RedirectToAction(nameof(Index));
            }
            return View(beneficiaire);
        }

        // GET: Beneficiaire/Edit/5
        [Authorize(Roles = "Administrateur")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var beneficiaire = await _context.Beneficiaires.FindAsync(id);
            if (beneficiaire == null)
            {
                return NotFound();
            }
            return View(beneficiaire);
        }

        // POST: Beneficiaire/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrateur")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nom,Adresse,Ville,CodePostal,Telephone,Email,DateInscription")] Beneficiaire beneficiaire)
        {
            if (id != beneficiaire.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(beneficiaire);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Bénéficiaire modifié avec succès!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BeneficiaireExists(beneficiaire.Id))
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
            return View(beneficiaire);
        }

        private bool BeneficiaireExists(int id)
        {
            return _context.Beneficiaires.Any(e => e.Id == id);
        }
    }
}

