using Hotellerie.Models.HotellerieModel;
using System.ComponentModel.DataAnnotations;

namespace Hotellerie_Mariam.Models.HotellerieModels
{
    public class Hotel
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom de l'hôtel est obligatoire.")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Le nom doit comporter entre 3 et 20 caractères.")]
        public string Nom { get; set; }

        [Range(1, 5, ErrorMessage = "Le nombre d'étoiles doit être compris entre 1 et 5.")]
        public int Etoiles { get; set; }

        [Required(ErrorMessage = "La ville est un champ requis.")]
        public string Ville { get; set; }

        [Required(ErrorMessage = "Le site web est obligatoire.")]
        [Url(ErrorMessage = "Veuillez entrer une URL valide.")]
        [Display(Name = "Site Web")]


        public string SiteWeb { get; set; }

        public string Tel {  get; set; }

        public string Pays { get; set; }

        public virtual ICollection<Appreciation>? Appreciations { get; set; }
    }
}

