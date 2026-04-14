using Microsoft.EntityFrameworkCore;
using BuisnessLogic.Data;
using WECOTE_Web_App.BuisnessLogic.Models.ParkingGarage;

namespace BuisnessLogic.Services
{
    public class ParkingGarageService
    {
        private readonly ApplicationDbContext _context;

        public ParkingGarageService(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<ParkingGarageModel> GetAllParkingGarages()
        {
            return _context.ParkingGarages
                           .Include(pg => pg.ParkingSpaces)
                           .ToList();
        }
    }
}
