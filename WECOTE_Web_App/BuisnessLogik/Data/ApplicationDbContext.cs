using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WECOTE_Web_App.BuisnessLogic.Models.ParkingGarage;
using WECOTE_Web_App.BuisnessLogic.Models.ParkingSpace;

namespace BuisnessLogic.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<ParkingSpaceModel> ParkingSpaces => Set<ParkingSpaceModel>();
        public DbSet<ParkingGarageModel> ParkingGarages => Set<ParkingGarageModel>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // 1. Wichtig: Zuerst die Basis-Logik für Identity ausführen
            base.OnModelCreating(builder);

            // 2. Nur wenn wir auf PostgreSQL (Npgsql) laufen
            if (Database.IsNpgsql())
            {
                foreach (var entity in builder.Model.GetEntityTypes())
                {
                    foreach (var property in entity.GetProperties())
                    {
                        // Prüfen, ob der Spaltentyp 'nvarchar' enthält (der SQL-Server-Dialekt)
                        if (property.GetColumnType()?.Contains("nvarchar", StringComparison.OrdinalIgnoreCase) == true)
                        {
                            // Wir löschen den Typ-Zwang im Speicher. 
                            // PostgreSQL wählt dann automatisch 'text' oder 'varchar'.
                            property.SetColumnType(null);
                        }
                    }
                }
            }
        }
    }
}