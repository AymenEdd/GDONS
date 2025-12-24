using System.ComponentModel.DataAnnotations;

namespace GDONS.Models
{
    public class Beneficiaire
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est requis")]
        [Display(Name = "Nom")]
        [StringLength(100)]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'adresse est requise")]
        [Display(Name = "Adresse")]
        [StringLength(200)]
        public string Adresse { get; set; } = string.Empty;

        [Display(Name = "Ville")]
        [StringLength(100)]
        public string? Ville { get; set; }

        [Display(Name = "Code Postal")]
        [StringLength(10)]
        public string? CodePostal { get; set; }

        [Phone(ErrorMessage = "Numéro de téléphone invalide")]
        [Display(Name = "Téléphone")]
        public string? Telephone { get; set; }

        [EmailAddress(ErrorMessage = "Email invalide")]
        [Display(Name = "Email")]
        public string? Email { get; set; }

        [Display(Name = "Date d'inscription")]
        [DataType(DataType.Date)]
        public DateTime DateInscription { get; set; } = DateTime.Now;

        public virtual ICollection<Distribution> Distributions { get; set; } = new List<Distribution>();
    }
}

