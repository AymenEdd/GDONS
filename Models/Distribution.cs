using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GDONS.Models
{
    public class Distribution
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "La date de distribution est requise")]
        [Display(Name = "Date de distribution")]
        [DataType(DataType.Date)]
        public DateTime DateDistribution { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "La quantité est requise")]
        [Display(Name = "Quantité")]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, double.MaxValue, ErrorMessage = "La quantité doit être supérieure à 0")]
        public decimal Quantite { get; set; }

        [Display(Name = "Description")]
        [StringLength(500)]
        public string? Description { get; set; }

        [Display(Name = "Statut")]
        [StringLength(50)]
        public string Statut { get; set; } = "Planifiée";

        // Foreign Keys
        [Required(ErrorMessage = "Le projet est requis")]
        [Display(Name = "Projet")]
        public int ProjetId { get; set; }

        [Required(ErrorMessage = "Le bénéficiaire est requis")]
        [Display(Name = "Bénéficiaire")]
        public int BeneficiaireId { get; set; }

        // Navigation properties
        [Display(Name = "Projet")]
        public virtual Projet? Projet { get; set; }

        [Display(Name = "Bénéficiaire")]
        public virtual Beneficiaire? Beneficiaire { get; set; }
    }
}

