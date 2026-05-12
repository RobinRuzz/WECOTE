using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WECOTE_Web_App.BuisnessLogic.Models.Booking;
using WECOTE_Web_App.BuisnessLogic.Models.ParkingGarage;
using WECOTE_Web_App.BuisnessLogic.Models.ParkingSpace;

namespace BuisnessLogic.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<ParkingSpaceModel> ParkingSpaces => Set<ParkingSpaceModel>();
        public DbSet<ParkingGarageModel> ParkingGarages => Set<ParkingGarageModel>();

        public DbSet<BookingModel> Bookings => Set<BookingModel>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // WICHTIG: Zuerst der base-Aufruf, damit Identity (AspNetRoles etc.) nicht wieder crasht!
            base.OnModelCreating(builder);

            // 1. Feste IDs für die Parkhäuser definieren (Beim Seeding braucht EF Core feste Guids)
            var kesselturmId = Guid.Parse("11111111-1111-0000-0000-000000000001");
            var altstadtId = Guid.Parse("22222222-2222-0000-0000-000000000002");
            var lukbId = Guid.Parse("33333333-3333-0000-0000-000000000003");
            var casinoId = Guid.Parse("44444444-4444-0000-0000-000000000004");

            // 2. Die 4 Parkhäuser erstellen
            builder.Entity<ParkingGarageModel>().HasData(
                new ParkingGarageModel { Id = kesselturmId, Name = "Parkhaus Kesselturm" },
                new ParkingGarageModel { Id = altstadtId, Name = "Parkhaus Altstadt" },
                new ParkingGarageModel { Id = lukbId, Name = "Parkhaus Luzerner Kantonalbank" },
                new ParkingGarageModel { Id = casinoId, Name = "Parkhaus Casino" }
            );

            // 3. Parkplätze generieren
            var spaces = new List<ParkingSpaceModel>();
            var garageIds = new[] { kesselturmId, altstadtId, lukbId, casinoId };
            int spaceIdCounter = 1;

            foreach (var garageId in garageIds)
            {
                for (int i = 1; i <= 10; i++)
                {
                    var space = new ParkingSpaceModel
                    {
                        // Eine eindeutige, feste ID für jeden der 40 Plätze generieren
                        Id = Guid.Parse($"00000000-0000-0000-0000-{spaceIdCounter:D12}"),
                        ParkingGarageId = garageId,
                        ParkingSpaceNumber = i,

                        // Standardwerte (Normaler Platz)
                        HasWallBox = false,
                        IsHandicapped = false,
                        IsSmallSpace = false,

                        // Setze den Status standardmäßig auf 'Free' (Passe den Enum-Namen an, falls er anders heißt)
                        ParkingSpaceState = WECOTE_Web_App.BuisnessLogic.Models.Enums.ParkingSpaceState.Free
                    };

                    // Spezial-Plätze verteilen:
                    if (i == 7 || i == 8)
                    {
                        space.HasWallBox = true; // 2 Wallbox-Plätze pro Parkhaus
                    }
                    else if (i == 9)
                    {
                        space.IsHandicapped = true; // 1 Behindertenparkplatz
                    }
                    else if (i == 10)
                    {
                        space.IsSmallSpace = true; // 1 Platz für kleine Autos
                    }

                    spaces.Add(space);
                    spaceIdCounter++;
                }
            }

            // Die generierten Plätze an EF Core übergeben
            builder.Entity<ParkingSpaceModel>().HasData(spaces);

            // 1. Die Administrator-Rolle anlegen
            string adminRoleId = "admin-role-0000-0000-000000000000";
            builder.Entity<IdentityRole>().HasData(new IdentityRole
            {
                Id = adminRoleId,
                Name = "Administrator",
                NormalizedName = "ADMINISTRATOR"
            });

            // 2. Den Admin-Benutzer anlegen
            string adminUserId = "admin-user-0000-0000-000000000000";
            var adminUser = new IdentityUser
            {
                Id = adminUserId,
                UserName = "a@b.c",
                NormalizedUserName = "A@B.C", // Wichtig für Logins: Alles großschreiben!
                Email = "a@b.c",
                NormalizedEmail = "A@B.C",
                EmailConfirmed = true, // Direkt bestätigt, damit Login klappt
                SecurityStamp = Guid.NewGuid().ToString("D") // Zwingend erforderlich für ASP.NET Identity
            };

            // 3. Das Passwort sicher verschlüsseln (Hashen)
            var passwordHasher = new PasswordHasher<IdentityUser>();
            adminUser.PasswordHash = passwordHasher.HashPassword(adminUser, "Abc123!");

            builder.Entity<IdentityUser>().HasData(adminUser);

            // 4. Den Benutzer mit der Administrator-Rolle verknüpfen
            builder.Entity<IdentityUserRole<string>>().HasData(new IdentityUserRole<string>
            {
                RoleId = adminRoleId,
                UserId = adminUserId
            });
        }
    }
}