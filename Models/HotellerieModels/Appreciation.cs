using Hotellerie_Mariam.Models.HotellerieModels;
using System.ComponentModel.DataAnnotations;

namespace Hotellerie.Models.HotellerieModel
{
    public class Appreciation
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom de la personne est obligatoire.")]
        [Display(Name = "Nom Personne")]
        public string NomPers { get; set; }

        [Required(ErrorMessage = "Le commentaire est obligatoire.")]
        [DataType(DataType.MultilineText)]
        public string Commentaire { get; set; }

        [Required(ErrorMessage = "La note est indispensable pour valider l'avis.")]
        [Range(1, 10, ErrorMessage = "La note doit être entre 1 et 10.")]
        public int Note { get; set; }

        // Clé étrangère
        public int HotelId { get; set; }

        // Propriété de navigation 
        public virtual Hotel? Hotel { get; set; }
    }
}