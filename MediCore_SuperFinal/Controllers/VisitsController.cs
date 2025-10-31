using MediCore_SuperFinal.Data;
using MediCore_SuperFinal.Models;
using medicore1.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace MediCore_SuperFinal.Controllers
{
    public class VisitsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<DoctorController> _logger;

        public VisitsController(ApplicationDbContext context, ILogger<DoctorController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // Get current logged-in doctor
        private async Task<Doctor?> GetCurrentDoctorAsync()
        {
            // Get the logged-in user's ID (from Users table)
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userIdString)) return null;

            if (int.TryParse(userIdString, out int userId))
            {
                return await _context.Doctors.FirstOrDefaultAsync(d => d.UserID == userId);
            }

            return null;
        }


        // GET: Visit/Create/5
        public IActionResult Create(int patientId)
        {
            var patient = _context.Patients.Find(patientId);
            if (patient == null) return NotFound();

            ViewBag.PatientName = $"{patient.FirstName} {patient.LastName}";

            var latestVisit = _context.Visits
                .Where(v => v.PatientID == patientId)
                .OrderByDescending(v => v.VisitDate)
                .FirstOrDefault();

            var visit = new Visit
            {
                PatientID = patient.PatientID,
                VisitDate = DateTime.Now
            };

            if (latestVisit != null)
            {
                visit.Diagnosis = latestVisit.Diagnosis;
                visit.Treatment = latestVisit.Treatment;
                visit.Instructions = latestVisit.Instructions;
                visit.Medication = latestVisit.Medication;
                visit.VisitSchedule = latestVisit.VisitSchedule;
                visit.BloodPressure = latestVisit.BloodPressure;
                visit.HeartRate = latestVisit.HeartRate;
                visit.Temperature = latestVisit.Temperature;
            }

            return View(visit);
        }

        // POST: Visit/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Visit visit)
        {
            if (!ModelState.IsValid)
            {
                var patient = _context.Patients.Find(visit.PatientID);
                ViewBag.PatientName = patient != null ? $"{patient.FirstName} {patient.LastName}" : "Unknown Patient";
                return View(visit);
            }

            try
            {
                _context.Visits.Add(visit);
                _context.SaveChanges();
                return RedirectToAction("PatientDetails", "Doctor", new { id = visit.PatientID });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error saving visit: {ex.Message}");
                var patient = _context.Patients.Find(visit.PatientID);
                ViewBag.PatientName = patient != null ? $"{patient.FirstName} {patient.LastName}" : "Unknown Patient";
                return View(visit);
            }
        }

        // GET: WriteInstructions
        public async Task<IActionResult> WriteInstructions(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null) return NotFound();

            var model = new WriteInstructionsViewModel
            {
                PatientId = patient.PatientID,
                PatientName = $"{patient.FirstName} {patient.LastName}",
                Age = CalculateAge(patient.DateOfBirth)
            };

            return View(model);
        }

        // POST: Save Instructions
        [HttpPost]
        public async Task<IActionResult> WriteInstructions(WriteInstructionsViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
            }

            try
            {
                var doctor = await GetCurrentDoctorAsync();
                if (doctor == null) return Content("Doctor not found for current user.");

                var instruction = new DoctorInstruction
                {
                    PatientID = model.PatientId,
                    DoctorID = doctor.DoctorID,
                    InstructionText = model.Instructions,
                    Timestamp = DateTime.Now,
                    DateGiven = DateTime.Now,
                    TargetAudience = "Nurse"
                };

                _context.DoctorInstructions.Add(instruction);
                await _context.SaveChangesAsync();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = "An error occurred while saving the instructions." });
            }
        }

        // GET: Prescribe Medication
        public async Task<IActionResult> Prescribe(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null) return NotFound();

            var doctor = await GetCurrentDoctorAsync();
            if (doctor == null) return Content("Doctor not found for current user.");
            // Populate Medications dropdown with robust error handling
            var medications = new List<SelectListItem>();
            try
            {
                var medicationCount = await _context.Medication.CountAsync();
                _logger.LogInformation($"Medications table contains {medicationCount} records.");

                medications = await _context.Medication
                    .Select(m => new SelectListItem
                    {
                        Value = m.MedicationID.ToString(),
                        Text = $"{m.Name} ({m.GenericName}, {m.Strength})"
                    })
                    .ToListAsync();

                _logger.LogInformation($"Medications retrieved: {medications.Count}");
                if (!medications.Any())
                {
                    _logger.LogWarning("No medications found in the database.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching medications from database. Exception: {Message}, Inner: {InnerException}", ex.Message, ex.InnerException?.Message);
                medications = new List<SelectListItem>();
            }

            var viewModel = new PrescribeViewModel
            {
                PatientID = patient.PatientID,
                PatientName = $"{patient.FirstName} {patient.LastName}",
                Age = CalculateAge(patient.DateOfBirth),
                DoctorName = $"{doctor.Name} {doctor.Surname} ({doctor.Specialty})",
                Medications = medications
            };

            return View(viewModel);
        }

        // POST: Prescribe Medication
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Prescribe(PrescribeViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { 
                    success = false, 
                    errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList() 
                });
            }

            var doctor = await GetCurrentDoctorAsync();
            if (doctor == null)
            {
                return Json(new { 
                    success = false, 
                    errors = new[] { "Doctor not found for current user." } 
                });
            }

            try
            {
                var prescription = new Prescription
                {
                    PatientID = viewModel.PatientID,
                    DoctorID = doctor.DoctorID,
                    MedicationID = viewModel.MedicationID,
                    Quantity = viewModel.Quantity,
                    Dosage = viewModel.Dosage,
                    Frequency = viewModel.Frequency,
                    Duration = viewModel.Duration,
                    AdditionalNotes = viewModel.AdditionalNotes,
                    DatePrescribed = DateTime.Now,
                    Status = ScriptStatus.New
                };

                _context.Prescriptions.Add(prescription);
                await _context.SaveChangesAsync();

                // Get patient name for the success message
                var patient = await _context.Patients.FindAsync(viewModel.PatientID);
                string patientName = patient != null 
                    ? $"{patient.FirstName} {patient.LastName}"
                    : "Unknown Patient";

                return Json(new { 
                    success = true, 
                    patientId = viewModel.PatientID,
                    patientName = patientName
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving prescription");
                return Json(new { 
                    success = false, 
                    errors = new[] { "An error occurred while saving the prescription." } 
                });
            }
        }

        private int CalculateAge(DateOnly dateOfBirth)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            int age = today.Year - dateOfBirth.Year;
            if (dateOfBirth > today.AddYears(-age)) age--;
            return age;
        }
    }
}
