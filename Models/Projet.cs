using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GDONS.Models
{
    public class Projet
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom du projet est requis")]
        [Display(Name = "Nom du projet")]
        [StringLength(200)]
        public string Nom { get; set; } = string.Empty;

        [Display(Name = "Description")]
        [StringLength(1000)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Le budget est requis")]
        [Display(Name = "Budget")]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Le budget doit être supérieur à 0")]
        public decimal Budget { get; set; }

        [Required(ErrorMessage = "La date de début est requise")]
        [Display(Name = "Date de début")]
        [DataType(DataType.Date)]
        public DateTime DateDebut { get; set; } = DateTime.Now;

        [Display(Name = "Date de fin")]
        [DataType(DataType.Date)]
        public DateTime? DateFin { get; set; }

        [Display(Name = "Statut")]
        [StringLength(50)]
        public string Statut { get; set; } = "En cours";

        // Navigation properties
        public virtual ICollection<Don> Dons { get; set; } = new List<Don>();
        public virtual ICollection<Distribution> Distributions { get; set; } = new List<Distribution>();

        [Display(Name = "Montant collecté")]
        [NotMapped]
        public decimal MontantCollecte => Dons?.Sum(d => d.Montant) ?? 0;

        [Display(Name = "Pourcentage réalisé")]
        [NotMapped]
        public decimal PourcentageRealise => Budget > 0 ? (MontantCollecte / Budget) * 100 : 0;
    }
}

