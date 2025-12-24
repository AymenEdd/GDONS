using System.ComponentModel.DataAnnotations;

namespace GDONS.Models
{
    public class Donateur
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est requis")]
        [Display(Name = "Nom")]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prénom est requis")]
        [Display(Name = "Prénom")]
        public string Prenom { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Email invalide")]
        [Display(Name = "Email")]
        public string? Email { get; set; }

        [Phone(ErrorMessage = "Numéro de téléphone invalide")]
        [Display(Name = "Téléphone")]
        public string? Telephone { get; set; }

        [Display(Name = "Adresse")]
        public string? Adresse { get; set; }

        [Display(Name = "Ville")]
        public string? Ville { get; set; }

        [Display(Name = "Code Postal")]
        public string? CodePostal { get; set; }

        [Display(Name = "Date d'inscription")]
        [DataType(DataType.Date)]
        public DateTime DateInscription { get; set; } = DateTime.Now;

        // Navigation property
        public virtual ICollection<Don> Dons { get; set; } = new List<Don>();

        [Display(Name = "Nom complet")]
        public string NomComplet => $"{Prenom} {Nom}";
    }
}

