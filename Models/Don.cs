using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GDONS.Models
{
    public class Don
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le montant est requis")]
        [Display(Name = "Montant")]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Le montant doit être supérieur à 0")]
        public decimal Montant { get; set; }

        [Required(ErrorMessage = "La date du don est requise")]
        [Display(Name = "Date du don")]
        [DataType(DataType.Date)]
        public DateTime DateDon { get; set; } = DateTime.Now;

        [Display(Name = "Type de don")]
        [StringLength(50)]
        public string TypeDon { get; set; } = "Financier"; // Financier ou Matériel

        [Display(Name = "Mode de paiement")]
        [StringLength(50)]
        public string? ModePaiement { get; set; }

        [Display(Name = "Description")]
        [StringLength(500)]
        public string? Description { get; set; }

        [Display(Name = "Statut")]
        [StringLength(50)]
        public string Statut { get; set; } = "En attente";

        // Foreign Keys
        [Required(ErrorMessage = "Le donateur est requis")]
        [Display(Name = "Donateur")]
        public int DonateurId { get; set; }

        [Display(Name = "Catégorie")]
        public int? CategorieId { get; set; }

        [Display(Name = "Projet")]
        public int? ProjetId { get; set; }

        // Navigation properties
        [Display(Name = "Donateur")]
        public virtual Donateur? Donateur { get; set; }

        [Display(Name = "Catégorie")]
        public virtual Categorie? Categorie { get; set; }

        [Display(Name = "Projet")]
        public virtual Projet? Projet { get; set; }
    }
}

