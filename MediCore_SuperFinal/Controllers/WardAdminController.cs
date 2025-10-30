using MediCore_SuperFinal.Data;
using MediCore_SuperFinal.Models;
using MediCore_SuperFinal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace medicore1.Controllers
{
    [Authorize(Roles = "Ward-Admin")]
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

            // Get new discharge requests
            var newRequests = _context.DischargeRequests
                                      .Include(r => r.Patient)
                                      .Where(r => !r.IsApproved)
                                      .ToList();

            ViewBag.DischargeRequests = newRequests;

            // Total patients in the system
            ViewBag.TotalPatients = _context.Patients.Count();

            ViewBag.PatientsInWard = _context.Patients
                .Include(p => p.Ward)
                .Where(p => p.WardID == 1)
                .Count();

            var oneWeekAgo = DateOnly.FromDateTime(DateTime.Now.AddDays(-7));
            ViewBag.RecentAdmissions = _context.Patients
                .Include(p => p.Bed)
                .ThenInclude(b => b.Room)
                .ThenInclude(r => r.Ward)
                .Where(p => p.AdmissionDate >= oneWeekAgo)
                .OrderByDescending(p => p.AdmissionDate)
                .Take(5)
                .ToList();

            // Total wards in the system
            ViewBag.TotalWards = _context.Wards.Count();

            // Total rooms in the system
            ViewBag.TotalRooms = _context.Rooms.Count();

            // Rooms in this ward (assuming WardID=1 for demo; replace with actual logic)
            ViewBag.RoomsInWard = _context.Rooms
                .Include(r => r.Ward)
                .Where(r => r.WardID == 1) // Replace 1 with actual WardID logic
                .Count();


            // Available beds (not assigned)
            ViewBag.AvailableBeds = _context.Beds
                .Count(b => b.Available == true);

            // Occupied beds (assigned to a patient)
            ViewBag.OccupiedBeds = _context.Beds
                .Count(b => b.Available == false);

            // Optional: populate urgent patients for table
            ViewBag.UrgentPatients = _context.Patients
                .Include(p => p.Bed)
                .ThenInclude(p => p.Room)
                .ThenInclude(r => r.Ward)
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
                .Where(b => b.Room.Ward.WardName.Contains(query) || b.Room.RoomNumber.Contains(query))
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
        public IActionResult RequestDischarge()
        {
            // Get all pending discharge requests
            var requests = _context.DischargeRequests
                                   .Include(r => r.Patient)
                                   .Where(r => !r.IsApproved) // show only pending requests
                                   .OrderByDescending(r => r.RequestDate)
                                   .ToList();

            return View(requests);
        }


        [HttpPost]
        [ValidateAntiForgeryToken] // Add this attribute for security
        public IActionResult ApproveDischarge(int id)
        {
            var request = _context.DischargeRequests
                                  .Include(r => r.Patient)
                                  .FirstOrDefault(r => r.RequestID == id);

            if (request == null) return NotFound();

            // Check if patient exists before modifying
            if (request.Patient == null)
            {
                // Handle case where patient might have been deleted
                _context.DischargeRequests.Remove(request);
                _context.SaveChanges();
                return Problem("The associated patient could not be found. The invalid request has been removed.");
            }

            request.IsApproved = true;
            request.ApprovedDate = DateTime.Now;
            request.ApprovedBy = User.Identity.Name;

            request.Patient.isActive = false;
            request.Patient.DischargeDate = DateTime.Now;
            request.Patient.DischargedBy = request.ApprovedBy;
            request.Patient.DischargeReason = "Approved by Ward Admin";

            // Free up the bed if one is assigned
            if (request.Patient.BedID.HasValue)
            {
                var bed = _context.Beds.Find(request.Patient.BedID.Value);
                if (bed != null)
                {
                    bed.Available = true;
                }
            }

            _context.SaveChanges();

            // No redirect here because AJAX handles it
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> GetDischargeNotifications()
        {
            try
            {
                var pendingRequests = await _context.DischargeRequests
                    .Where(r => !r.IsApproved)
                    .Include(r => r.Patient)
                    .OrderByDescending(r => r.RequestDate)
                    .Select(r => new
                    {
                        RequestID = r.RequestID,
                        PatientName = r.Patient.FullName,
                        RequestedBy = r.RequestedBy,
                        RequestDate = r.RequestDate,
                        PatientID = r.PatientID,
                        IsNew = r.RequestDate >= DateTime.Now.AddHours(-24) // Mark as new if within last 24 hours
                    })
                    .Take(10) // Limit to 10 most recent
                    .ToListAsync();

                return Json(pendingRequests);
            }
            catch (Exception ex)
            {
                // Log the error if you have logging configured
                return Json(new List<object>());
            }
        }

        public async Task<IActionResult> ConsumablesIndex(string? name, DateTime? startDate, DateTime? endDate, int? wardId, string? status)
        {
            var query = _context.Consumables
                .Include(c => c.Ward)
                .Include(c => c.ConsumableRequests)
                .AsQueryable();

            // Filter by name
            if (!string.IsNullOrEmpty(name))
            {
                query = query.Where(c => c.Name.Contains(name));
            }

            // Filter by date range
            if (startDate.HasValue)
            {
                query = query.Where(c => c.DateAdded >= startDate.Value);
            }
            if (endDate.HasValue)
            {
                query = query.Where(c => c.DateAdded <= endDate.Value);
            }

            // Filter by ward
            if (wardId.HasValue)
            {
                query = query.Where(c => c.WardID == wardId.Value);
            }

            // Default to active if no status is provided
            if (string.IsNullOrEmpty(status))
            {
                status = "active";
            }

            // Filter by status (active/inactive)
            if (status == "active")
            {
                query = query.Where(c => c.IsActive);
            }
            else if (status == "inactive")
            {
                query = query.Where(c => !c.IsActive);
            }

            // Pass filter values back to View for persistence
            ViewBag.NameFilter = name;
            ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");
            ViewBag.WardList = new SelectList(_context.Wards, "WardID", "WardName");
            ViewBag.StatusFilter = status;

            var consumables = await query
                .OrderBy(c => c.Name)
                .ToListAsync();

            return View(consumables);
        }

        [HttpGet]
        public async Task<IActionResult> RequestMore(int id)
        {
            var consumable = await _context.Consumables.FindAsync(id);
            if (consumable == null) return NotFound();

            return View(consumable);
        }

        [HttpPost]
        public async Task<IActionResult> RequestMore(int id, int qty = 0)
        {
            var c = await _context.Consumables.FindAsync(id);
            if (c == null) return NotFound();

            var qtyToRequest = qty > 0 ? qty : (c.ReorderLevel * 2);
            var req = new ConsumableRequest
            {
                ConsumableId = c.ConsumableID,
                RequestedQuantity = qtyToRequest,
                RequestDate = DateTime.Now,
                IsReceived = false
            };
            _context.ConsumableRequests.Add(req);
            await _context.SaveChangesAsync();
            return View(c);
        }

        [HttpPost]
        public async Task<IActionResult> SubmitRequestMore(int consumableId, int qty, string wardId, DateTime requestDate)
        {
            var c = await _context.Consumables.FindAsync(consumableId);
            if (c == null) return NotFound();

            var req = new ConsumableRequest
            {
                ConsumableId = c.ConsumableID,
                RequestedQuantity = qty,
                WardID = c.WardID,
                RequestDate = requestDate,
                IsReceived = false,
                RequestedById = User?.Identity?.Name
            };

            _context.ConsumableRequests.Add(req);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Requested {qty} of {c.Name} for ward {wardId}.";

            return RedirectToAction(nameof(ConsumablesIndex));
        }

    }
}
