using GDONS.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GDONS.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Don> Dons { get; set; }
        public DbSet<Donateur> Donateurs { get; set; }
        public DbSet<Categorie> Categories { get; set; }
        public DbSet<Projet> Projets { get; set; }
        public DbSet<Beneficiaire> Beneficiaires { get; set; }
        public DbSet<Distribution> Distributions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuration des relations
            modelBuilder.Entity<Don>()
                .HasOne(d => d.Donateur)
                .WithMany(d => d.Dons)
                .HasForeignKey(d => d.DonateurId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Don>()
                .HasOne(d => d.Categorie)
                .WithMany(c => c.Dons)
                .HasForeignKey(d => d.CategorieId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Don>()
                .HasOne(d => d.Projet)
                .WithMany(p => p.Dons)
                .HasForeignKey(d => d.ProjetId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Distribution>()
                .HasOne(d => d.Projet)
                .WithMany(p => p.Distributions)
                .HasForeignKey(d => d.ProjetId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Distribution>()
                .HasOne(d => d.Beneficiaire)
                .WithMany(b => b.Distributions)
                .HasForeignKey(d => d.BeneficiaireId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ApplicationUser>()
                .HasOne(u => u.Donateur)
                .WithMany()
                .HasForeignKey(u => u.DonateurId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<ApplicationUser>()
                .HasOne(u => u.Beneficiaire)
                .WithMany()
                .HasForeignKey(u => u.BeneficiaireId)
                .OnDelete(DeleteBehavior.SetNull);

            // Seed data
            modelBuilder.Entity<Categorie>().HasData(
                new Categorie { Id = 1, Nom = "Argent", Description = "Dons en espèces" },
                new Categorie { Id = 2, Nom = "Matériel", Description = "Dons de matériel et équipements" },
                new Categorie { Id = 3, Nom = "Vêtements", Description = "Dons de vêtements" },
                new Categorie { Id = 4, Nom = "Nourriture", Description = "Dons de nourriture" },
                new Categorie { Id = 5, Nom = "Autre", Description = "Autres types de dons" }
            );
        }
    }
}

