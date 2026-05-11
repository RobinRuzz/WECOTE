using BuisnessLogic.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using WECOTE_Web_App.BuisnessLogic.Models.ParkingSpace;

namespace BuisnessLogic.Services
{
    public class ParkingSpaceService
    {
        private readonly ApplicationDbContext _context;

        public ParkingSpaceService(ApplicationDbContext _context)
        {
            this._context = _context;
        }

        public async Task<List<ParkingSpaceModel>> GetParkingSpaces(Guid parkingGarageId)
        {
            return await _context.ParkingSpaces.Where(parkingSpace => parkingSpace.ParkingGarageId == parkingGarageId).ToListAsync();
        }
    }
}
