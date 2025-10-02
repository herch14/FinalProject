using MediCore_SuperFinal.Data;
using MediCore_SuperFinal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace MediCore_SuperFinal.Controllers
{
    [Authorize(Roles = "Doctor")]
    public class DoctorController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<DoctorController> _logger;

        public DoctorController(ApplicationDbContext context, ILogger<DoctorController> logger)
        {
            _context = context;
            _logger = logger;
        }

        private async Task<Doctor?> GetCurrentDoctorAsync()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdString, out int userId)) return null;
            return await _context.Doctors.FirstOrDefaultAsync(d => d.UserID == userId);
        }

        // Dashboard / Patient List
        public async Task<IActionResult> PatientList()
        {
            var patients = await _context.Patients
                                         .Include(p => p.Visits)
                                         .Include(p => p.Ward)
                                         .Include(p => p.Room)
                                         .ToListAsync();

            // Display message if redirected after discharge request
            if (TempData["Message"] != null)
                ViewBag.Message = TempData["Message"];

            return View(patients);
        }

        // Patient Details
        public async Task<IActionResult> PatientDetails(int id)
        {
            var patient = await _context.Patients
                                        .Include(p => p.Visits)
                                        .Include(p => p.Ward)
                                        .Include(p => p.Room)
                                        .Include(p => p.Treatments)
                                        .Include(p => p.Prescriptions)
                                        .FirstOrDefaultAsync(p => p.PatientID == id);

            if (patient == null) return NotFound();
            return View(patient);
        }

        // Request Discharge - Sends instruction to Ward Admin
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RequestDischarge(int id)
        {
            var patient = _context.Patients.Find(id);
            if (patient == null) return NotFound();

            var request = new DischargeRequest
            {
                PatientID = patient.PatientID,
                RequestedBy = User.Identity?.Name,
                RequestDate = DateTime.Now,
                
            };

            _context.DischargeRequests.Add(request);
            _context.SaveChanges();

            TempData["Message"] = $"Discharge request for {patient.FullName} sent to Ward Admin.";
            return RedirectToAction(nameof(PatientList));
        }

        // Actual Discharge (Ward Admin action) - Marks patient as inactive
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Discharge(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null) return NotFound();

            patient.isActive = false;

            try
            {
                await _context.SaveChangesAsync();
                TempData["Message"] = $"{patient.FullName} has been discharged successfully.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error discharging patient ID {id}");
                TempData["Error"] = $"Failed to discharge {patient.FullName}. Try again.";
            }

            return RedirectToAction(nameof(PatientList));
        }

        // Example: Doctor Dashboard
        public async Task<IActionResult> DoctorDashboard(string searchString)
        {
            var patientsQuery = _context.Patients
                                        .Include(p => p.Visits)
                                        .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
                patientsQuery = patientsQuery.Where(p =>
                    p.FirstName.Contains(searchString) ||
                    p.LastName.Contains(searchString) ||
                    p.Email.Contains(searchString));

            var patients = await patientsQuery.ToListAsync();
            return View(patients);
        }

        // Other actions like Visits, Prescriptions, Treatments, etc.
        // Keep your previous implementations for VisitPatient, Prescribe, FollowUp, etc.

        // You can also include helper methods like CalculateAge as before
        private int CalculateAge(DateOnly dob)
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            int age = today.Year - dob.Year;
            if (dob > today.AddYears(-age)) age--;
            return age;
        }
    }
}
