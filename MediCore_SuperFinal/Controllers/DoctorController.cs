using MediCore_SuperFinal.Data;
using MediCore_SuperFinal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using System.Globalization;
using System.Text.Json;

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

        // ===========================
        // VISITS
        // ===========================
        public async Task<IActionResult> Visits()
        {
            var visits = await _context.Visits
                                       .Include(v => v.Patient)
                                       .OrderByDescending(v => v.VisitDate)
                                       .ToListAsync();
            return View(visits);
        }

        // VisitPatient GET
        public async Task<IActionResult> VisitPatient(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null) return NotFound();

            ViewBag.PatientName = $"{patient.FirstName} {patient.LastName}";

            var medications = await _context.Medication
                .Select(m => new { m.MedicationID, DisplayName = $"{m.Name} ({m.GenericName}, {m.Strength})" })
                .ToListAsync();

            ViewBag.Medications = medications;

            var visit = new Visit
            {
                PatientID = id,
                VisitDate = DateTime.Now
            };

            return View(visit);
        }

        // VisitPatient POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VisitPatient(Visit visit)
        {
            ModelState.Remove("Patient");

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return Json(new { success = false, errors });
            }

            var patient = await _context.Patients.FindAsync(visit.PatientID);
            if (patient == null) return Json(new { success = false, errors = new[] { "Invalid Patient ID." } });

            visit.VisitDate = DateTime.Now;
            _context.Visits.Add(visit);
            await _context.SaveChangesAsync();

            return Json(new { success = true, patientId = visit.PatientID });
        }

        // ===========================
        // PRESCRIPTIONS
        // ===========================
        public async Task<IActionResult> Prescriptions()
        {
            var prescriptions = await _context.Prescriptions
                                              .Include(p => p.Patient)
                                              .Include(p => p.Doctor)
                                              .OrderByDescending(p => p.DatePrescribed)
                                              .ToListAsync();
            return View(prescriptions);
        }

        // GET: Prescribe
        [HttpGet]
        public async Task<IActionResult> Prescribe(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null) return NotFound("Patient not found.");

            var doctor = await GetCurrentDoctorAsync();
            if (doctor == null) return Content("Doctor not found for current user.");

            var medications = await _context.Medication
                .Select(m => new SelectListItem
                {
                    Value = m.MedicationID.ToString(),
                    Text = $"{m.Name} ({m.GenericName}, {m.Strength})"
                })
                .ToListAsync();

            var model = new PrescribeViewModel
            {
                PatientID = patient.PatientID,
                PatientName = $"{patient.FirstName} {patient.LastName}",
                Age = CalculateAge(patient.DateOfBirth),
                DoctorID = doctor.DoctorID,
                DoctorName = $"{doctor.Name} {doctor.Surname} ({doctor.Specialty})",
                Medications = medications
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Prescribe(PrescribeViewModel model)
        {
            var currentDoctor = await GetCurrentDoctorAsync();

            if (!ModelState.IsValid)
            {
                model.DoctorName = currentDoctor != null
                    ? $"{currentDoctor.Name} {currentDoctor.Surname} ({currentDoctor.Specialty})"
                    : "Unknown Doctor";
                model.DoctorID = currentDoctor?.DoctorID ?? 0;
                model.Medications = await _context.Medication
                    .Select(m => new SelectListItem
                    {
                        Value = m.MedicationID.ToString(),
                        Text = $"{m.Name} ({m.GenericName}, {m.Strength})"
                    })
                    .ToListAsync();

                return View(model);
            }

            if (currentDoctor == null) return Content("Doctor not found for current user.");

            var selectedMedication = await _context.Medication
                .FirstOrDefaultAsync(m => m.MedicationID == model.MedicationID);

            if (selectedMedication == null)
            {
                ModelState.AddModelError("MedicationID", "Selected medication is invalid.");
                model.Medications = await _context.Medication
                    .Select(m => new SelectListItem
                    {
                        Value = m.MedicationID.ToString(),
                        Text = $"{m.Name} ({m.GenericName}, {m.Strength})"
                    })
                    .ToListAsync();

                return View(model);
            }

            var prescription = new Prescription
            {
                PatientID = model.PatientID,
                DoctorID = currentDoctor.DoctorID,
                MedicationID = selectedMedication.MedicationID,
                Quantity = model.Quantity,
                Dosage = model.Dosage,
                Frequency = model.Frequency,
                Duration = model.Duration,
                AdditionalNotes = model.AdditionalNotes,
                DatePrescribed = DateTime.Now,
                Status = ScriptStatus.New
            };

            _context.Prescriptions.Add(prescription);
            await _context.SaveChangesAsync();

            return RedirectToAction("PatientDetails", new { id = model.PatientID });
        }

        // ===========================
        // FOLLOW-UPS
        // ===========================

        // GET
        [HttpGet("Doctor/FollowUp/{id}")]
        public async Task<IActionResult> FollowUp(int id)
        {
            var visit = await _context.Visits
                .Include(v => v.Patient)
                    .ThenInclude(p => p.Ward)
                .Include(v => v.Patient)
                    .ThenInclude(p => p.Room)
                .FirstOrDefaultAsync(v => v.VisitID == id);

            if (visit == null) return NotFound("Visit not found.");

            // Map Visit → FollowUpViewModel
            var vm = new FollowUpViewModel
            {
                VisitID = visit.VisitID,
                PatientID = visit.PatientID,
                PatientName = $"{visit.Patient?.FirstName} {visit.Patient?.LastName}",
                UrgencyLevel = visit.Patient?.UrgencyLevel ?? "N/A",
                PreviousDiagnosis = visit.Diagnosis ?? string.Empty,
            };
            return View(vm);
        }

        // POST
        [HttpPost("Doctor/FollowUp/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> FollowUp(int id, FollowUpViewModel model)
        {
            var visit = await _context.Visits
                .Include(v => v.Patient)
                .FirstOrDefaultAsync(v => v.VisitID == id);

            if (visit == null) return NotFound("Visit not found.");

            if (!ModelState.IsValid) return View(visit);

            visit.IsFollowUpRequired = false; // mark original visit complete

            var followUpVisit = new Visit
            {
                PatientID = visit.PatientID,
                VisitDate = DateTime.Now,
                Diagnosis = model.CurrentCondition,
                Instructions = $"Follow-Up Notes:\nCondition: {model.CurrentCondition}\nMedication Updates: {model.MedicationUpdates ?? "None"}\nInstructions: {model.Instructions}",
                IsFollowUpRequired = model.IsFollowUpRequired,
            };

            _context.Visits.Add(followUpVisit);
            _context.Visits.Update(visit);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Follow-up completed successfully!";
            return RedirectToAction("Schedule");
        }

        // ===========================
        // PATIENTS
        // ===========================
        public async Task<IActionResult> PatientList()
        {
            var patients = await _context.Patients
                                         .Include(p => p.Visits)
                                         .Include(p => p.Ward)
                                         .Include(p => p.Room)
                                         .Where(p => p.isActive)
                                         .ToListAsync();

            if (TempData["Message"] != null)
                ViewBag.Message = TempData["Message"];

            return View(patients);
        }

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
                RequestDate = DateTime.Now
            };

            _context.DischargeRequests.Add(request);
            _context.SaveChanges();

            TempData["Message"] = $"Discharge request for {patient.FullName} sent to Ward Admin.";
            return RedirectToAction(nameof(PatientList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Discharge(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null) return NotFound();

            patient.isActive = false;
            await _context.SaveChangesAsync();

            TempData["Message"] = $"{patient.FullName} has been discharged successfully.";
            return RedirectToAction(nameof(PatientList));
        }

        // ===========================
        // DASHBOARD / HISTORY / RECORDS
        // ===========================
        public async Task<IActionResult> DoctorDashboard(string month = null)
        {
            var today = DateTime.Now;
            DateTime currentMonth;

            // Parse the requested month or default to current month
            if (string.IsNullOrEmpty(month) || !DateTime.TryParseExact(month, "yyyy-MM", 
                CultureInfo.InvariantCulture, DateTimeStyles.None, out currentMonth))
            {
                currentMonth = new DateTime(today.Year, today.Month, 1);
            }

            // Store the current month in ViewData for the view
            ViewData["CurrentMonth"] = currentMonth;

            var patientsQuery = _context.Patients
                .Include(p => p.Visits)
                .Where(p => p.isActive)
                .AsQueryable();

            var model = await patientsQuery.ToListAsync();
            return View(model);
        }

        private int CalculateAge(DateOnly dob)
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            int age = today.Year - dob.Year;
            if (dob > today.AddYears(-age)) age--;
            return age;
        }

        public async Task<IActionResult> PatientHistory(int id)
        {
            var patient = await _context.Patients.Include(p => p.Visits).FirstOrDefaultAsync(p => p.PatientID == id);
            if (patient == null) return NotFound();
            return View(patient);
        }

        public async Task<IActionResult> AllRecords()
        {
            var model = new AllRecordsViewModel
            {
                Visits = await _context.Visits
                    .Include(v => v.Patient)
                    .Include(v => v.PrescribedMedication)  // Updated to use new navigation property
                    .OrderByDescending(v => v.VisitDate)
                    .ToListAsync(),
                    
                Prescriptions = await _context.Prescriptions
                    .Include(p => p.Patient)
                    .Include(p => p.Doctor)
                    .Include(p => p.Medication)
                    .OrderByDescending(p => p.DatePrescribed)
                    .ToListAsync()
            };
            return View(model);
        }



        public async Task<IActionResult> Schedule()
        {
            var upcomingVisits = await _context.Visits
                                               .Where(v => v.IsFollowUpRequired && v.FollowUpDate >= DateTime.Now)
                                               .Include(v => v.Patient)
                                                   .ThenInclude(p => p.Ward)
                                               .Include(v => v.Patient)
                                                   .ThenInclude(p => p.Room)
                                               .OrderBy(v => v.FollowUpDate)
                                               .ToListAsync();
            return View(upcomingVisits);
        }

        [HttpGet]
        public async Task<IActionResult> GetFollowUpNotifications()
        {
            try
            {
                var now = DateTime.Now;
                var recentThreshold = now.AddHours(-24);
                var upcomingThreshold = now.AddDays(7);

                var followUps = await _context.Visits
                    .Where(v => v.IsFollowUpRequired && v.FollowUpDate.HasValue &&
                                (v.FollowUpDate >= now && v.FollowUpDate <= upcomingThreshold ||
                                 v.VisitDate >= recentThreshold))
                    .Include(v => v.Patient)
                    .OrderBy(v => v.FollowUpDate)
                    .Select(v => new
                    {
                        VisitID = v.VisitID,
                        PatientName = $"{v.Patient.FirstName} {v.Patient.LastName}",
                        FollowUpDate = v.FollowUpDate,
                        IsNew = v.VisitDate >= recentThreshold,
                        PatientID = v.PatientID
                    })
                    .Take(5)
                    .ToListAsync();

                return Json(followUps);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching follow-up notifications.");
                return Json(new List<object>());
            }
        }

        //[HttpPost]
        //public async Task<IActionResult> MarkAllNotificationsRead()
        //{
        //    try
        //    {
        //        var doctor = await GetCurrentDoctorAsync();
        //        if (doctor == null) return NotFound();

        //        var notifications = await _context.Visits
        //            .Where(v => v.IsFollowUpRequired && !v.IsRead)
        //            .ToListAsync();

        //        foreach (var notification in notifications)
        //        {
        //            notification.IsRead = true;
        //        }

        //        await _context.SaveChangesAsync();
        //        return Ok();
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"Error marking notifications as read: {ex.Message}");
        //        return StatusCode(500);
        //    }
        //}
    }
}
