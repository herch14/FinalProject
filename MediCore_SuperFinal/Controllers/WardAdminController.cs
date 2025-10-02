using MediCore_SuperFinal.Data;
using MediCore_SuperFinal.Models;
using MediCore_SuperFinal.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace medicore1.Controllers
{
    public class WardAdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public WardAdminController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Dashboard()
        {
            // Total patients in the system
            ViewBag.TotalPatients = _context.Patients.Count();


            // Available beds (not assigned)
            ViewBag.AvailableBeds = _context.Beds
                .Count(b => b.Available == true);

            // Occupied beds (assigned to a patient)
            ViewBag.OccupiedBeds = _context.Beds
                .Count(b => b.Available == false);

            // Optional: populate urgent patients for table
            ViewBag.UrgentPatients = _context.Patients
                .Include(p => p.Ward)
                .Include(p => p.Bed)
                .Where(p => p.UrgencyLevel == "High")
                .ToList();

            ViewBag.WardNamesJson = JsonSerializer.Serialize(_context.Wards.Select(w => w.WardName));
            ViewBag.WardCountsJson = JsonSerializer.Serialize(_context.Wards.Select(w => w.Patients.Count));

            return View();
        }

        public async Task<IActionResult> BedsList(string? status)
        {
            var beds = await _context.Beds.Include(p => p.Room).ThenInclude(b => b.Ward).ToListAsync();
            if (!string.IsNullOrEmpty(status))
            {
                if (status == "Available")
                {
                    beds = beds.Where(b => b.Available == true).ToList();
                }
                if (status == "Occupied")
                {
                    beds = beds.Where(b => b.Available == false).ToList();
                }
            }
            return View(beds);
        }
        public async Task<IActionResult> SearchBeds(string query, string status)
        {
            var filteredBeds = await _context.Beds
                .Include(b => b.Room)
                .ThenInclude(b => b.Ward)
                .Where(b => b.Room.RoomNumber.Contains(query))
                .ToListAsync();
            if (!string.IsNullOrEmpty(status))
            {
                if (status == "Available")
                {
                    filteredBeds = filteredBeds.Where(b => b.Available == true).ToList();
                }
                else if (status == "Occupied")
                {
                    filteredBeds = filteredBeds.Where(b => !b.Available == true).ToList();
                }
            }
            return View("BedsList", filteredBeds);
        }

        public async Task<IActionResult> BedDetails(int id)
        {
            var bed = await _context.Beds
                .Include(b => b.Room)
                .ThenInclude(b => b.Ward)
                .FirstOrDefaultAsync(b => b.BedID == id);

            if (bed == null)
            {
                return NotFound(new { Message = $"Bed with ID {id} was not found." });
            }

            var patient = await _context.Patients
                .FirstOrDefaultAsync(p => p.BedID == id);

            var model = new BedDetailsViewModel
            {
                BedID = bed.BedID,
                BedNumber = bed.BedNumber,
                WardName = bed.Room?.Ward?.WardName ?? "Unknown",
                RoomNumber = bed.Room?.RoomNumber ?? "Unknown",
                AvailabilityStatus = bed.Available,
                AssignedPatient = patient
            };

            return View(model);
        }
    }
}
