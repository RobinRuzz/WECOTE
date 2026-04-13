using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WECOTE_Web_App.Models;

namespace WECOTE_Web_App.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<ParkingSpaceModel> ParkingSpaces => Set<ParkingSpaceModel>();

        public DbSet<ParkingGarageModel> ParkingGarages => Set<ParkingGarageModel>();
    }
}
