using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GDONS.Data;
using GDONS.Models;
using Microsoft.AspNetCore.Identity;
using System.Text;

namespace GDONS.Controllers
{
    [Authorize(Roles = "Administrateur")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            var stats = new
            {
                TotalDonateurs = _context.Donateurs.Count(),
                TotalDons = _context.Dons.Count(),
                TotalMontant = _context.Dons.Sum(d => (decimal?)d.Montant) ?? 0,
                TotalProjets = _context.Projets.Count(),
                TotalBeneficiaires = _context.Beneficiaires.Count(),
                TotalDistributions = _context.Distributions.Count()
            };
            ViewBag.Stats = stats;
            return View();
        }

        // Gestion des donateurs
        public async Task<IActionResult> Donateurs()
        {
            var donateurs = await _context.Donateurs
                .Include(d => d.Dons)
                .OrderBy(d => d.Nom)
                .ToListAsync();
            return View(donateurs);
        }

        // Gestion des dons
        public async Task<IActionResult> Dons()
        {
            var dons = await _context.Dons
                .Include(d => d.Donateur)
                .Include(d => d.Projet)
                .Include(d => d.Categorie)
                .OrderByDescending(d => d.DateDon)
                .ToListAsync();
            return View(dons);
        }

        // Gestion des projets
        public async Task<IActionResult> Projets()
        {
            var projets = await _context.Projets
                .Include(p => p.Dons)
                .Include(p => p.Distributions)
                .OrderByDescending(p => p.DateDebut)
                .ToListAsync();
            return View(projets);
        }

        // Gestion des bénéficiaires
        public async Task<IActionResult> Beneficiaires()
        {
            var beneficiaires = await _context.Beneficiaires
                .Include(b => b.Distributions)
                .OrderBy(b => b.Nom)
                .ToListAsync();
            return View(beneficiaires);
        }

        // Gestion des distributions
        public async Task<IActionResult> Distributions()
        {
            var distributions = await _context.Distributions
                .Include(d => d.Projet)
                .Include(d => d.Beneficiaire)
                .OrderByDescending(d => d.DateDistribution)
                .ToListAsync();
            return View(distributions);
        }

        // Page des rapports
        public IActionResult Rapports()
        {
            var stats = new
            {
                TotalDonateurs = _context.Donateurs.Count(),
                TotalDons = _context.Dons.Count(),
                TotalMontant = _context.Dons.Sum(d => (decimal?)d.Montant) ?? 0,
                TotalProjets = _context.Projets.Count(),
                TotalBeneficiaires = _context.Beneficiaires.Count(),
                TotalDistributions = _context.Distributions.Count()
            };
            ViewBag.Stats = stats;
            return View();
        }

        // Export CSV
        public async Task<IActionResult> ExportCSV(string type)
        {
            var csv = new StringBuilder();
            
            switch (type.ToLower())
            {
                case "donateurs":
                    var donateurs = await _context.Donateurs
                        .Include(d => d.Dons)
                        .ToListAsync();
                    
                    csv.AppendLine("ID,Nom,Prénom,Email,Téléphone,Adresse,Ville,Code Postal,Nombre de Dons,Total des Dons,Date d'Inscription");
                    foreach (var d in donateurs)
                    {
                        var nombreDons = d.Dons?.Count ?? 0;
                        var totalDons = d.Dons?.Sum(don => don.Montant) ?? 0;
                        csv.AppendLine($"\"{d.Id}\",\"{d.Nom}\",\"{d.Prenom}\",\"{d.Email}\",\"{d.Telephone}\",\"{d.Adresse}\",\"{d.Ville}\",\"{d.CodePostal}\",{nombreDons},{totalDons},\"{d.DateInscription:yyyy-MM-dd}\"");
                    }
                    break;
                    
                case "dons":
                    var dons = await _context.Dons
                        .Include(d => d.Donateur)
                        .Include(d => d.Projet)
                        .Include(d => d.Categorie)
                        .ToListAsync();
                    
                    csv.AppendLine("ID,Date,Donateur,Projet,Catégorie,Montant,Type,Mode de Paiement,Statut,Description");
                    foreach (var d in dons)
                    {
                        var donateur = d.Donateur != null ? $"{d.Donateur.Nom} {d.Donateur.Prenom}" : "N/A";
                        var projet = d.Projet?.Nom ?? "N/A";
                        var categorie = d.Categorie?.Nom ?? "N/A";
                        csv.AppendLine($"\"{d.Id}\",\"{d.DateDon:yyyy-MM-dd}\",\"{donateur}\",\"{projet}\",\"{categorie}\",{d.Montant},\"{d.TypeDon}\",\"{d.ModePaiement}\",\"{d.Statut}\",\"{d.Description}\"");
                    }
                    break;
                    
                case "projets":
                    var projets = await _context.Projets
                        .Include(p => p.Dons)
                        .Include(p => p.Distributions)
                        .ToListAsync();
                    
                    csv.AppendLine("ID,Nom,Description,Budget,Montant Collecté,Pourcentage,Date Début,Date Fin,Statut");
                    foreach (var p in projets)
                    {
                        var montantCollecte = p.Dons?.Sum(d => d.Montant) ?? 0;
                        var pourcentage = p.Budget > 0 ? (montantCollecte / p.Budget * 100) : 0;
                        csv.AppendLine($"\"{p.Id}\",\"{p.Nom}\",\"{p.Description}\",{p.Budget},{montantCollecte},{pourcentage:F2},\"{p.DateDebut:yyyy-MM-dd}\",\"{p.DateFin:yyyy-MM-dd}\",\"{p.Statut}\"");
                    }
                    break;
                    
                case "beneficiaires":
                    var beneficiaires = await _context.Beneficiaires
                        .Include(b => b.Distributions)
                        .ToListAsync();
                    
                    csv.AppendLine("ID,Nom,Adresse,Ville,Code Postal,Téléphone,Email,Nombre de Distributions,Date d'Inscription");
                    foreach (var b in beneficiaires)
                    {
                        var nombreDistributions = b.Distributions?.Count ?? 0;
                        csv.AppendLine($"\"{b.Id}\",\"{b.Nom}\",\"{b.Adresse}\",\"{b.Ville}\",\"{b.CodePostal}\",\"{b.Telephone}\",\"{b.Email}\",{nombreDistributions},\"{b.DateInscription:yyyy-MM-dd}\"");
                    }
                    break;
                    
                default:
                    return BadRequest("Type d'export non valide");
            }
            
            var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray();
            return File(bytes, "text/csv", $"{type}_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
        }

        // Export Excel (pour l'instant retourne CSV)
        public async Task<IActionResult> ExportExcel(string type)
        {
            // TODO: Implémenter avec EPPlus pour un vrai fichier Excel
            // Pour l'instant, on retourne du CSV qui s'ouvre dans Excel
            var result = await ExportCSV(type);
            if (result is FileContentResult fileResult)
            {
                return File(fileResult.FileContents, "application/vnd.ms-excel", 
                    fileResult.FileDownloadName.Replace(".csv", ".xls"));
            }
            return result;
        }

        // Export PDF (pour l'instant retourne un message)
        public IActionResult ExportPDF(string type)
        {
            // TODO: Implémenter avec iText7 ou DinkToPdf
            TempData["Message"] = "L'export PDF sera disponible prochainement. Utilisez CSV ou Excel pour le moment.";
            return RedirectToAction("Rapports");
        }
    }
}