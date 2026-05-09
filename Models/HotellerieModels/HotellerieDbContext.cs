using Hotellerie.Models.HotellerieModel;
using Microsoft.EntityFrameworkCore;

namespace Hotellerie_Mariam.Models.HotellerieModels
{
    public class HotellerieDbContext : DbContext
    {
        // Le constructeur transmet les options (chaîne de connexion) à la classe de base
        public HotellerieDbContext(DbContextOptions<HotellerieDbContext> options)
            : base(options)
        {
        }

        // DbSet représente la table "Hotels" dans la base de données
        public virtual DbSet<Hotel> Hotels { get; set; }

        public virtual DbSet<Appreciation> Appreciations { get; set; }
    }
}
