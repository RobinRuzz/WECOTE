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
            base.OnModelCreating(builder);
        }
    }
}