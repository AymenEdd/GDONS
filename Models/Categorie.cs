using System.ComponentModel.DataAnnotations;

namespace GDONS.Models
{
    public class Categorie
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom de la catégorie est requis")]
        [Display(Name = "Nom de la catégorie")]
        [StringLength(100)]
        public string Nom { get; set; } = string.Empty;

        [Display(Name = "Description")]
        [StringLength(500)]
        public string? Description { get; set; }

        // Navigation property
        public virtual ICollection<Don> Dons { get; set; } = new List<Don>();
    }
}

