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
            if (!int.TryParse(userIdString, out int userId))
                return null;

            return await _context.Doctors.FirstOrDefaultAsync(d => d.UserID == userId);
        }
        // Doctor Dashboard
        public async Task<IActionResult> DoctorDashboard(string searchString)
        {
            var patientsQuery = _context.Patients
                .Include(p => p.Visits)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                patientsQuery = patientsQuery.Where(p =>
                    p.FirstName.Contains(searchString) ||
                    p.LastName.Contains(searchString) ||
                    p.Email.Contains(searchString));
            }

            var patients = await patientsQuery.ToListAsync();
            return View(patients);
        }

        // Patient List
        public async Task<IActionResult> PatientList()
        {
            var patients = await _context.Patients
                                         .Include(p => p.Visits)
                                         .Include(p => p.Ward)
                                         .Include(p => p.Room)
                                         .ToListAsync();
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

        // Discharge Patient
        [HttpPost]
        public async Task<IActionResult> Discharge(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null) return NotFound();

            patient.isActive = false;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error discharging patient: {ex.Message}, Inner: {ex.InnerException?.Message}");
                ModelState.AddModelError("", "An error occurred while discharging the patient.");
                return RedirectToAction(nameof(PatientList));
            }
            return RedirectToAction(nameof(PatientList));
        }

        // Visits for all patients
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
            if (patient == null)
            {
                Console.WriteLine($"Patient with ID {id} not found.");
                return NotFound();
            }
            ViewBag.Medications = _context.Medication
                .Select(m => new { m.MedicationID, DisplayName = m.Name + " (" + m.Strength + ")" })
                .ToList();
            ViewBag.PatientName = $"{patient.FirstName} {patient.LastName}";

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
                Console.WriteLine("Validation errors: " + string.Join(", ", errors));
                return Json(new { success = false, errors });
            }

            var patient = await _context.Patients.FindAsync(visit.PatientID);
            if (patient == null)
            {
                Console.WriteLine($"Patient with ID {visit.PatientID} not found.");
                return Json(new { success = false, errors = new[] { "Invalid Patient ID." } });
            }

            visit.VisitDate = DateTime.Now;
            _context.Visits.Add(visit);
            await _context.SaveChangesAsync();

            return Json(new { success = true, patientId = visit.PatientID });
        }

        // Treatments
        public async Task<IActionResult> Treatments()
        {
            var treatments = await _context.Treatments
                                           .Include(t => t.Patient)
                                           .OrderByDescending(t => t.Timestamp)
                                           .ToListAsync();
            return View(treatments);
        }

        // Prescriptions
        public async Task<IActionResult> Prescriptions()
        {
            var prescriptions = await _context.Prescriptions
                                              .Include(p => p.Patient)
                                              .Include(p => p.Doctor)
                                              .OrderByDescending(p => p.DatePrescribed)
                                              .ToListAsync();
            return View(prescriptions);
        }

        // GET: Prescribe Medication
        [HttpGet]
        public async Task<IActionResult> Prescribe(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null)
            {
                _logger.LogWarning($"Patient with ID {id} not found.");
                return NotFound("Patient not found.");
            }

            var doctor = await GetCurrentDoctorAsync();
            if (doctor == null)
            {
                _logger.LogWarning("Doctor not found for current user.");
                return Content("Doctor not found for current user.");
            }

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

                try
                {
                    var medications = await _context.Medication
                        .Select(m => new SelectListItem
                        {
                            Value = m.MedicationID.ToString(),
                            Text = $"{m.Name} ({m.GenericName}, {m.Strength})"
                        })
                        .ToListAsync();
                    model.Medications = medications;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error re-fetching medications for validation error.");
                    model.Medications = new List<SelectListItem>();
                }

                return View(model);
            }

            if (currentDoctor == null)
            {
                _logger.LogError("Doctor not found for prescription submission.");
                return Content("Doctor not found for current user.");
            }

            var selectedMedication = await _context.Medication
                .FirstOrDefaultAsync(m => m.MedicationID == model.MedicationID);

            if (selectedMedication == null)
            {
                ModelState.AddModelError("MedicationID", "Selected medication is invalid.");

                model.DoctorName = $"{currentDoctor.Name} {currentDoctor.Surname} ({currentDoctor.Specialty})";
                model.DoctorID = currentDoctor.DoctorID;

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
                MedicationID = selectedMedication.MedicationID, // ✅ store FK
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

            _logger.LogInformation($"Prescription created for PatientID {model.PatientID} with Medication {prescription.Medication}.");

            return RedirectToAction("PatientDetails", new { id = model.PatientID });
        }


        // Follow-Up GET
        [HttpGet]
        public async Task<IActionResult> FollowUp(int id)
        {
            var visit = await _context.Visits
                .Include(v => v.Patient)
                    .ThenInclude(p => p.Ward)
                .Include(v => v.Patient)
                    .ThenInclude(p => p.Room)
                .FirstOrDefaultAsync(v => v.VisitID == id);

            if (visit == null)
            {
                _logger.LogWarning($"Visit with ID {id} not found.");
                return NotFound("Visit not found.");
            }

            return View(visit);
        }

        // Follow-Up POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PerformFollowUp(int id, string CurrentCondition, string MedicationUpdates, string Instructions, DateTime? NextFollowUpDate, bool IsFollowUpRequired)
        {
            var visit = await _context.Visits
                .Include(v => v.Patient)
                .FirstOrDefaultAsync(v => v.VisitID == id);

            if (visit == null)
            {
                _logger.LogWarning($"Visit with ID {id} not found.");
                return NotFound("Visit not found.");
            }

            if (string.IsNullOrWhiteSpace(CurrentCondition) || string.IsNullOrWhiteSpace(Instructions))
            {
                ModelState.AddModelError("", "Current Condition and Instructions are required.");
                return View("FollowUp", visit);
            }

            // Mark the original visit as completed (remove from follow-up schedule)
            visit.IsFollowUpRequired = false;

            // Create a new follow-up visit record
            var followUpVisit = new Visit
            {
                PatientID = visit.PatientID,
                VisitDate = DateTime.Now,
                Diagnosis = CurrentCondition,
                Instructions = $"Follow-Up Notes:\nCondition: {CurrentCondition}\nMedication Updates: {MedicationUpdates ?? "None"}\nInstructions: {Instructions}",
                IsFollowUpRequired = IsFollowUpRequired,
                FollowUpDate = NextFollowUpDate
            };

            try
            {
                _context.Visits.Add(followUpVisit);
                _context.Visits.Update(visit); // Update the original visit
                await _context.SaveChangesAsync();
                _logger.LogInformation($"Follow-up visit created for PatientID {visit.PatientID}, VisitID {followUpVisit.VisitID}. Original visit (ID {visit.VisitID}) marked as completed.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving follow-up visit for PatientID {PatientID}.", visit.PatientID);
                ModelState.AddModelError("", "An error occurred while saving the follow-up.");
                return View("FollowUp", visit);
            }

            return RedirectToAction("Schedule");
        }

        private int CalculateAge(DateOnly dob)
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            int age = today.Year - dob.Year;
            if (dob > today.AddYears(-age)) age--;
            return age;
        }



        // Patient History
        public async Task<IActionResult> PatientHistory(int id)
        {
            var patient = await _context.Patients
                                        .Include(p => p.Visits)
                                        .FirstOrDefaultAsync(p => p.PatientID == id);

            if (patient == null) return NotFound();

            return View(patient);
        }

        // All Records
        public async Task<IActionResult> AllRecords()
        {
            var model = new AllRecordsViewModel
            {
                Visits = await _context.Visits.Include(v => v.Patient).ToListAsync(),
                Treatments = await _context.Treatments.Include(t => t.Patient).ToListAsync(),
                Prescriptions = await _context.Prescriptions.Include(p => p.Patient).Include(p => p.Doctor).Include(p=>p.Medication).ToListAsync()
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
            _logger.LogInformation($"Upcoming follow-up visits retrieved: {upcomingVisits.Count}");
            return View(upcomingVisits);
        }




        [HttpGet]
        public async Task<IActionResult> GetFollowUpNotifications()
        {
            try
            {
                var now = DateTime.Now;
                var recentThreshold = now.AddHours(-24); // New follow-ups in last 24 hours
                var upcomingThreshold = now.AddDays(7); // Upcoming follow-ups in next 7 days

                var followUps = await _context.Visits
                    .Where(v => v.IsFollowUpRequired && v.FollowUpDate.HasValue &&
                                (v.FollowUpDate >= now && v.FollowUpDate <= upcomingThreshold || // Upcoming
                                 v.VisitDate >= recentThreshold)) // Recently added
                    .Include(v => v.Patient)
                    .OrderBy(v => v.FollowUpDate)
                    .Select(v => new
                    {
                        PatientName = $"{v.Patient.FirstName} {v.Patient.LastName}",
                        FollowUpDate = v.FollowUpDate,
                        IsNew = v.VisitDate >= recentThreshold,
                        PatientID = v.PatientID
                    })
                    .Take(5) // Limit to 5 notifications
                    .ToListAsync();

                _logger.LogInformation($"Retrieved {followUps.Count} follow-up notifications.");
                return Json(followUps);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching follow-up notifications.");
                return Json(new List<object>());
            }
        }
    }
}
