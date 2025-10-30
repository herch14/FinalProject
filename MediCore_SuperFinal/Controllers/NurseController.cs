using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using MediCore_SuperFinal.Data;
using MediCore_SuperFinal.Models;
using MediCore_SuperFinal.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MediCore_SuperFinal.Controllers
{
    [Authorize] // assumes cookie auth + roles if you use them
    public class NurseController : Controller
    {
        private readonly ApplicationDbContext _context;
        public NurseController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult NurseDashboard()
        {
            ViewData["ActivePage"] = "Dashboard";

            var model = new NurseDashboardViewModel
            {
                PatientsTreatedToday = 120,
                PatientsWaiting = 30,
                NoShows = 5,
                AvgTreatmentTime = 15,
                AvgWaitingTime = 20,
                HourLabels = new List<string> { "08", "09", "10", "11", "12", "13", "14", "15" },
                PatientsTreatedPerHour = new List<int> { 5, 15, 20, 25, 40, 30, 15, 10 },
                PatientsTreatedPerBranch = new List<int> { 50, 70, 60, 80, 40 },
                PatientsTreatedPerDepartment = new List<int> { 30, 60, 45, 25, 15 },
                
                BranchSummaries = new List<BranchSummary>
        {
            new BranchSummary { BranchId = "BR01", Queue = 10, AvgWait = 15, AvgTreatment = 12, CountersOpen = 3 },
            new BranchSummary { BranchId = "BR02", Queue = 5, AvgWait = 10, AvgTreatment = 8, CountersOpen = 2 },
            new BranchSummary { BranchId = "BR03", Queue = 15, AvgWait = 20, AvgTreatment = 18, CountersOpen = 4 }
        },
                Actions = new List<QuickAction>
        {
            new QuickAction { Name = "Record Vitals", Icon = "bi-person-plus", Url = "~/Nurse/NurseRecordVitalsIndex" },
            new QuickAction { Name = "Administer Meds", Icon = "bi-thermometer-half", Url = "/~/urse/NurseAdministerMedsIndex" },
            new QuickAction { Name = "Treat Patients", Icon = "bi-clock-history", Url = "/~/urse/NurseTreatmentIndex" }

        },
                RecentInstructions = new List<RecentInstruction>
        {
            new RecentInstruction { PatientName = "John Doe", Instruction = "Administer IV", DateGiven = DateTime.Now.AddHours(-2) },
            new RecentInstruction { PatientName = "Jane Smith", Instruction = "Dress Wound", DateGiven = DateTime.Now.AddHours(-1) }
        },
                CalendarEvents = new List<NurseEvent>
    {
        new NurseEvent { Title = "Administer IV - John", EventDate = DateTime.Now },
        new NurseEvent { Title = "Check Vitals - Jane", EventDate = DateTime.Now.AddDays(1) },
        new NurseEvent { Title = "Follow-up - Peter", EventDate = DateTime.Now.AddDays(2) }
    }
            };

            return View(model);
        }


        // Helper: current user's role (falls back to username if role claim not present)
        private string NurseGetCurrentUserRole()
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (!string.IsNullOrEmpty(role)) return role;
            return User.Identity?.Name ?? string.Empty;
        }

        // INDEX: List of patients
        public async Task<IActionResult> NurseAdministerMedsIndex()
        {
            var patients = await _context.Patients
                .AsNoTracking()
                .OrderBy(p => p.FirstName)
                .ToListAsync();

            return View(patients);
        }

        // DETAILS: Full patient details + meds history + allergies
        public async Task<IActionResult> NurseAdministerMedsDetails(int patientId)
        {
            // Include Allergies so the viewmodel can use its computed Allergy property
            var patient = await _context.Patients
                .Include(p => p.Allergy)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.PatientID == patientId);

            if (patient == null) return NotFound();

            var administrations = await _context.MedicationAdministrations
                .Where(a => a.PatientId == patientId)
                .Include(a => a.Medication)
                .OrderByDescending(a => a.DateAdministered)
                .AsNoTracking()
                .ToListAsync();

            var vm = new PatientMedicationDetailsViewModel
            {
                Patient = patient,
                AdministrationHistory = administrations
                // No need to assign Allergies manually; vm.Allergy will automatically pull from patient.Allergies
            };

            return View(vm);
        }

        // GET: Administer medication form
        public async Task<IActionResult> NurseAdministerMedsCreate(int patientId, bool showScheduled = false)
        {
            var role = NurseGetCurrentUserRole();
            if (string.IsNullOrEmpty(role)) return Unauthorized("User role not found.");

            var medications = await _context.Medication
                .AsNoTracking()
                .Where(m => showScheduled || m.Schedule < 5)
                .Select(m => new MedicationDropdownItem
                {
                    Value = m.MedicationID,
                    Text = m.Name,
                    Schedule = m.Schedule
                })
                .ToListAsync();

            var patient = await _context.Patients
                .Include(p => p.Allergy) // Include Allergies so the view can access them if needed
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.PatientID == patientId);

            if (patient == null) return NotFound();

            var vm = new MedicationAdministrationViewModel
            {
                PatientId = patientId,
                Patient = patient,
                AdministeredBy = User.Identity?.Name ?? role,
                UserRole = role,
                MedicationList = medications,
                ShowScheduled = showScheduled
            };

            return View(vm);
        }

        // POST: Administer medication
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NurseAdministerMedsCreate(MedicationAdministrationViewModel model)
        {
            var role = NurseGetCurrentUserRole();
            if (string.IsNullOrEmpty(role)) return Unauthorized("User role not found.");

            if (!ModelState.IsValid)
            {
                model.MedicationList = await NurseAdministerMedsGetMedicationsForDropdown(role, model.ShowScheduled);
                return View(model);
            }

            var medication = await _context.Medication
                .AsNoTracking()
                .SingleOrDefaultAsync(m => m.MedicationID == model.MedicationId);

            if (medication == null)
            {
                ModelState.AddModelError("MedicationId", "Medication not found.");
                model.MedicationList = await NurseAdministerMedsGetMedicationsForDropdown(role, model.ShowScheduled);
                return View(model);
            }

            if (role.Equals("Nurse", StringComparison.OrdinalIgnoreCase) && medication.Schedule >= 5)
            {
                ModelState.AddModelError("MedicationId",
                    $"You are not authorized to administer {medication.Name} (Schedule {medication.Schedule}). Please select another medication.");
                model.MedicationList = await NurseAdministerMedsGetMedicationsForDropdown(role, model.ShowScheduled);
                return View(model);
            }

            var administration = new MedicationAdministration
            {
                PatientId = model.PatientId,
                MedicationId = medication.MedicationID,
                AdministeredBy = User.Identity?.Name ?? role,
                DateAdministered = DateTime.Now,
                Dose = model.Dose,
                Route = model.Route,
                Notes = model.Notes
            };

            _context.MedicationAdministrations.Add(administration);
            await _context.SaveChangesAsync();

            TempData["Message"] = $"Medication {medication.Name} administered successfully.";
            return RedirectToAction("NurseAdministerMedsDetails", new { patientId = model.PatientId });
        }

        // Helper to repopulate dropdown
        private async Task<List<MedicationDropdownItem>> NurseAdministerMedsGetMedicationsForDropdown(string role, bool showScheduled)
        {
            return await _context.Medication
                .AsNoTracking()
                .Where(m => showScheduled || m.Schedule < 5)
                .Select(m => new MedicationDropdownItem
                {
                    Value = m.MedicationID,
                    Text = m.Name,
                    Schedule = m.Schedule
                })
                .ToListAsync();
        }



        // ================= LIST ALL PATIENTS =================
        public async Task<IActionResult> NurseRecordVitalsIndex(string searchString)
        {
            var patients = _context.Patients.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
                patients = patients.Where(p => p.FirstName.Contains(searchString) || p.LastName.Contains(searchString));

            ViewBag.ShowActions = true;
            return View(await patients.ToListAsync());
        }

        // ================= RECORD VITALS =================
        public async Task<IActionResult> NurseRecordVitalsRecord(int patientId)
        {
            var patient = await _context.Patients.FindAsync(patientId);
            if (patient == null) return NotFound();

            var vitals = await _context.VitalRecords
                .Where(v => v.PatientID == patientId && !v.IsDeleted)
                .OrderByDescending(v => v.Timestamp)
                .ToListAsync();

            var vm = new VitalsViewModel
            {
                Patient = patient,
                NewRecord = new VitalRecord
                {
                    PatientID = patientId,
                    RecordedBy = User.Identity?.Name
                },
                Records = vitals
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NurseRecordVitalsAdd(VitalRecord record)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                Console.WriteLine("ModelState Errors: " + string.Join(" | ", errors));

                TempData["ErrorMessage"] = "⚠️ Failed to add vital record. Please check your inputs.";
                return RedirectToAction("NurseRecordVitalsRecord", new { patientId = record.PatientID });
            }

            record.Timestamp = DateTime.Now;
            record.RecordedBy ??= User.Identity?.Name;
            record.IsDeleted = false;

            _context.VitalRecords.Add(record);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "✅ Vital record added successfully.";
            return RedirectToAction("NurseRecordVitalsRecord", new { patientId = record.PatientID });
        }


        // ================= VITALS DETAILS =================
        public async Task<IActionResult> NurseRecordVitalsDetails(int patientId)
        {
            var patient = await _context.Patients.FindAsync(patientId);
            if (patient == null) return NotFound();

            var vitals = await _context.VitalRecords
                .Where(v => v.PatientID == patientId && !v.IsDeleted)
                .OrderByDescending(v => v.Timestamp)
                .ToListAsync();

            ViewBag.Patient = patient;
            return View(vitals);
        }

        // ================= EDIT VITALS =================
        public async Task<IActionResult> NurseRecordVitalsEdit(int id)
        {
            var record = await _context.VitalRecords.FindAsync(id);
            if (record == null || record.IsDeleted) return NotFound();

            var patient = await _context.Patients.FindAsync(record.PatientID);
            ViewBag.Patient = patient;
            return View(record);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NurseRecordVitalsEdit(VitalRecord record)
        {
            if (ModelState.IsValid)
            {
                record.RecordedBy ??= User.Identity?.Name;
                _context.VitalRecords.Update(record);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "✅ Vital record updated successfully.";
                return RedirectToAction(nameof(NurseRecordVitalsRecord), new { patientId = record.PatientID });
            }

            TempData["ErrorMessage"] = "⚠️ Failed to update vital record.";
            var patient = await _context.Patients.FindAsync(record. PatientID  );
            ViewBag.Patient = patient;
            return View(record);
        }

        // ================= SOFT DELETE =================
        public async Task<IActionResult> NurseRecordVitalsSoftDelete(int id)
        {
            var record = await _context.VitalRecords.FindAsync(id);
            if (record == null || record.IsDeleted) return NotFound();
            return View(record);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NurseRecordVitalsSoftDeleteAjax(int id)
        {
            var record = await _context.VitalRecords.FirstOrDefaultAsync(r => r.VitalRecordID == id);
            if (record == null)
                return Json(new { success = false, message = "Record not found." });

            record.IsDeleted = true;
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        // ================= PATIENT PROFILE WITH VITALS =================
        public async Task<IActionResult> NurseRecordVitalsProfile(int patientId)
        {
            var patient = await _context.Patients
                .Include(p => p.Vitals.Where(v => !v.IsDeleted))
                .FirstOrDefaultAsync(p => p.PatientID == patientId);

            if (patient == null) return NotFound();
            return View(patient);
        }

        // ================= LIST PATIENTS =================
        public async Task<IActionResult> NurseTreatmentIndex(string searchString)
        {
            var patients = _context.Patients.Include(p => p.Treatments).AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                patients = patients.Where(p => p.FirstName.Contains(searchString)
                                            || p.LastName.Contains(searchString));
            }

            return View(await patients.ToListAsync());
        }

        // ================= ADD TREATMENT =================
        public async Task<IActionResult> NurseTreatmentAdd(int patientId)
        {
            var patient = await _context.Patients.FindAsync(patientId);
            if (patient == null) return NotFound();

            var treatment = new Treatment
            {
                PatientID = patientId,
                Timestamp = DateTime.Now
            };

            ViewBag.Patient = patient;
            return View(treatment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NurseTreatmentAdd(Treatment treatment)
        {
            if (!ModelState.IsValid)
            {
                var patient = await _context.Patients.FindAsync(treatment.PatientID);
                ViewBag.Patient = patient;
                return View(treatment);
            }

            treatment.Timestamp = DateTime.Now;
            treatment.TreatedBy = User.Identity?.Name ?? "Unknown";

            // Prevent EF from validating the navigation property
            treatment.Patient = null;

            _context.Treatments.Add(treatment);
            await _context.SaveChangesAsync();

            TempData["Success"] = "✅ Treatment saved successfully!";
            return RedirectToAction(nameof(NurseTreatmentDetails), new { patientId = treatment.PatientID });
        }

        // ================= TREATMENT HISTORY =================
        public async Task<IActionResult> NurseTreatmentDetails(int patientId)
        {
            var patient = await _context.Patients
                .Include(p => p.Treatments)
                .FirstOrDefaultAsync(p => p.PatientID == patientId);

            if (patient == null) return NotFound();

            var treatments = patient.Treatments
                .OrderByDescending(t => t.Timestamp)
                .ToList();

            ViewBag.Patient = patient;
            return View(treatments);
        }

        // ================= EDIT TREATMENT =================
        public async Task<IActionResult> NurseTreatmentEdit(int id)
        {
            var treatment = await _context.Treatments.FindAsync(id);
            if (treatment == null) return NotFound();

            var patient = await _context.Patients.FindAsync(treatment.PatientID);
            ViewBag.Patient = patient;

            return View(treatment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NurseTreatmentEdit(Treatment treatment)
        {
            if (!ModelState.IsValid)
            {
                var patient = await _context.Patients.FindAsync(treatment.PatientID);
                ViewBag.Patient = patient;
                return View(treatment);
            }

            try
            {
                treatment.Patient = null; // Prevent EF validation of navigation property
                _context.Treatments.Update(treatment);
                await _context.SaveChangesAsync();

                TempData["Success"] = "✅ Treatment updated successfully!";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Treatments.Any(t => t.TreatmentID == treatment.TreatmentID))
                    return NotFound();
                throw;
            }

            return RedirectToAction(nameof(NurseTreatmentDetails), new { patientId = treatment.PatientID });
        }


        // DOCTOR ADVICE
        public async Task<IActionResult> NurseDoctorAdviceIndex(string? searchTerm)
        {
            var instructions = _context.DoctorInstructions
                .Include(d => d.Patient)
                .Where(d => !d.IsDeleted)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();

                if (int.TryParse(searchTerm, out int patientId))
                {
                    instructions = instructions.Where(d => d.PatientID == patientId);
                }
                else
                {
                    instructions = instructions.Where(d =>
                        d.Patient.FirstName.ToLower().Contains(searchTerm));
                }
            }

            var result = await instructions
                .OrderByDescending(d => d.DateGiven)
                .ToListAsync();

            return View(result);
        }

        public async Task<IActionResult> NurseDoctorAdviceDetails(int id)
        {
            var instruction = await _context.DoctorInstructions
                .Include(d => d.Patient)
                .FirstOrDefaultAsync(d => d.InstructionID == id && !d.IsDeleted);

            if (instruction == null) return NotFound();

            return View(instruction);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NurseDoctorAdviceDelete(int id)
        {
            var instruction = await _context.DoctorInstructions.FindAsync(id);
            if (instruction == null) return NotFound();

            instruction.IsDeleted = true;
            _context.Update(instruction);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Instruction deleted successfully.";
            return RedirectToAction(nameof(NurseDoctorAdviceIndex));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NurseDoctorAdviceMarkCompleted(int id)
        {
            var instruction = await _context.DoctorInstructions.FindAsync(id);
            if (instruction == null) return NotFound();

            instruction.Status = "Completed";
            _context.Update(instruction);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Instruction marked as completed.";
            return RedirectToAction(nameof(NurseDoctorAdviceIndex));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult NurseDoctorAdviceRequestClarification(int id)
        {
            var instruction = _context.DoctorInstructions.Find(id);
            if (instruction == null) return NotFound();

            // TODO: integrate with actual notification system
            TempData["Message"] = $"Doctor has been notified to clarify instruction #{id}.";

            return RedirectToAction(nameof(NurseDoctorAdviceIndex));
        }

        // PATIENTS
        public async Task<IActionResult> Index(string searchString)
        {
            var patients = from p in _context.Patients
                           select p;

            if (!string.IsNullOrEmpty(searchString))
            {
                patients = patients.Where(p => p.FirstName.Contains(searchString));
            }

            return View(await patients.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var patient = await _context.Patients
                .FirstOrDefaultAsync(m => m.PatientID == id);

            if (patient == null) return NotFound();

            return View(patient);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FirstName,LastName,DateOfBirth,Gender")] Patient patient)
        {
            if (ModelState.IsValid)
            {
                _context.Add(patient);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(patient);
        }

        // Edit GET
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var patient = await _context.Patients.FindAsync(id);
            if (patient == null) return NotFound();

            return View(patient);
        }

        // Edit POST - NOTE: bind to PatientID which matches model
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PatientID,FirstName,LastName,DateOfBirth,Gender")] Patient patient)
        {
            if (id != patient.PatientID) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(patient);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PatientExists(patient.PatientID))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(patient);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var patient = await _context.Patients
                .FirstOrDefaultAsync(m => m.PatientID == id);
            if (patient == null) return NotFound();

            return View(patient);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient != null)
            {
                _context.Patients.Remove(patient);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool PatientExists(int id)
        {
            return _context.Patients.Any(e => e.PatientID == id);
        }

        // Logout
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}
