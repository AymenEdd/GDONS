using Microsoft.AspNetCore.Identity;

namespace GDONS.Models
{
    public class ApplicationUser : IdentityUser
    {
        [PersonalData]
        public string? Nom { get; set; }

        [PersonalData]
        public string? Prenom { get; set; }

        [PersonalData]
        public DateTime? DateInscription { get; set; } = DateTime.Now;

        // Relation avec Donateur si l'utilisateur est un donateur
        public int? DonateurId { get; set; }
        public virtual Donateur? Donateur { get; set; }

        // Relation avec Bénéficiaire si l'utilisateur est un bénéficiaire
        public int? BeneficiaireId { get; set; }
        public virtual Beneficiaire? Beneficiaire { get; set; }
    }
}

