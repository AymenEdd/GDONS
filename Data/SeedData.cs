using GDONS.Models;
using Microsoft.AspNetCore.Identity;

namespace GDONS.Data
{
    public static class SeedData
    {
        public static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            string[] roles = { "Administrateur", "Donateur", "Beneficiaire" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }

        public static async Task SeedUsersAsync(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            // Créer l'administrateur
            if (await userManager.FindByEmailAsync("admin@gdons.com") == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = "admin@gdons.com",
                    Email = "admin@gdons.com",
                    EmailConfirmed = true,
                    Nom = "Admin",
                    Prenom = "Système",
                    DateInscription = DateTime.Now
                };

                var result = await userManager.CreateAsync(admin, "Admin@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Administrateur");
                }
            }

            // Créer un donateur de test
            if (await userManager.FindByEmailAsync("donateur@gdons.com") == null)
            {
                var donateurUser = new ApplicationUser
                {
                    UserName = "donateur@gdons.com",
                    Email = "donateur@gdons.com",
                    EmailConfirmed = true,
                    Nom = "Dupont",
                    Prenom = "Jean",
                    DateInscription = DateTime.Now
                };

                var result = await userManager.CreateAsync(donateurUser, "Donateur@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(donateurUser, "Donateur");

                    // Créer le donateur associé
                    var donateur = new Donateur
                    {
                        Nom = "Dupont",
                        Prenom = "Jean",
                        Email = "donateur@gdons.com",
                        Telephone = "0123456789",
                        Adresse = "123 Rue de la Charité",
                        Ville = "Paris",
                        CodePostal = "75001",
                        DateInscription = DateTime.Now
                    };

                    context.Donateurs.Add(donateur);
                    await context.SaveChangesAsync();

                    donateurUser.DonateurId = donateur.Id;
                    await userManager.UpdateAsync(donateurUser);
                }
            }

            // Créer un bénéficiaire de test
            if (await userManager.FindByEmailAsync("beneficiaire@gdons.com") == null)
            {
                var beneficiaireUser = new ApplicationUser
                {
                    UserName = "beneficiaire@gdons.com",
                    Email = "beneficiaire@gdons.com",
                    EmailConfirmed = true,
                    Nom = "Martin",
                    Prenom = "Marie",
                    DateInscription = DateTime.Now
                };

                var result = await userManager.CreateAsync(beneficiaireUser, "Beneficiaire@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(beneficiaireUser, "Beneficiaire");

                    // Créer le bénéficiaire associé
                    var beneficiaire = new Beneficiaire
                    {
                        Nom = "Martin",
                        Adresse = "456 Avenue de l'Espoir",
                        Ville = "Lyon",
                        CodePostal = "69001",
                        Telephone = "0987654321",
                        Email = "beneficiaire@gdons.com",
                        DateInscription = DateTime.Now
                    };

                    context.Beneficiaires.Add(beneficiaire);
                    await context.SaveChangesAsync();

                    beneficiaireUser.BeneficiaireId = beneficiaire.Id;
                    await userManager.UpdateAsync(beneficiaireUser);
                }
            }

            // Créer des projets de test
            if (!context.Projets.Any())
            {
                var projets = new[]
                {
                    new Projet
                    {
                        Nom = "Aide aux familles démunies",
                        Description = "Projet d'aide alimentaire et matérielle pour les familles en difficulté",
                        Budget = 50000,
                        DateDebut = DateTime.Now.AddMonths(-2),
                        DateFin = DateTime.Now.AddMonths(4),
                        Statut = "En cours"
                    },
                    new Projet
                    {
                        Nom = "Éducation pour tous",
                        Description = "Fourniture de matériel scolaire et soutien éducatif",
                        Budget = 30000,
                        DateDebut = DateTime.Now.AddMonths(-1),
                        DateFin = DateTime.Now.AddMonths(5),
                        Statut = "En cours"
                    },
                    new Projet
                    {
                        Nom = "Urgence sanitaire",
                        Description = "Aide médicale d'urgence pour les personnes vulnérables",
                        Budget = 75000,
                        DateDebut = DateTime.Now,
                        DateFin = DateTime.Now.AddMonths(3),
                        Statut = "En cours"
                    }
                };

                context.Projets.AddRange(projets);
                await context.SaveChangesAsync();
            }
        }
    }
}

