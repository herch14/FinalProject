using System.Security.Claims;
using MediCore_SuperFinal.Data;
using MediCore_SuperFinal.Models;
using MediCore_SuperFinal.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MediCore_SuperFinal.Controllers
{
    public class NursingSisterController : Controller
    {
        private readonly ApplicationDbContext _context;
        public NursingSisterController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= Dashboard =================
        public IActionResult NursingSisterDashboard()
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
            new QuickAction { Name = "Record Vitals", Icon = "bi-person-plus", Url = "/Nurse/NursingSisterRecordVitalsRecord" },
            new QuickAction { Name = "Administer Meds", Icon = "bi-thermometer-half", Url = "/Nurse/NursingSisterAdministerMedsCreate" },
            new QuickAction { Name = "Treat Patients", Icon = "bi-clock-history", Url = "/Nurse/NursingSisterTreatmentAdd" }
        },
                RecentInstructions = new List<RecentInstruction>
        {
            new RecentInstruction { PatientName = "John Doe", Instruction = "Administer IV", DateGiven = DateTime.Now.AddHours(-2) },
            new RecentInstruction { PatientName = "Jane Smith", Instruction = "Dress Wound", DateGiven = DateTime.Now.AddHours(-1) }
        }
            };

            return View(model);
        }

        // ================= Helper: Get current user role =================
        private string NursingSisterGetCurrentUserRole()
        {
            return User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        }

        // ================= Administer Medication =================
        public async Task<IActionResult> NursingSisterAdministerMedsIndex()
        {
            var patients = await _context.Patients
                .AsNoTracking()
                .OrderBy(p => p.FirstName)
                .ToListAsync();

            return View(patients);
        }

        public async Task<IActionResult> NursingSisterAdministerMedsDetails(int patientId)
        {
            var patient = await _context.Patients
                .Include(p => p.Allergies)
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
            };

            return View(vm);
        }

        // GET: Administer medication form
        public async Task<IActionResult> NursingSisterAdministerMedsCreate(int patientId)
        {
            var role = NursingSisterGetCurrentUserRole();
            if (string.IsNullOrEmpty(role)) return Unauthorized("User role not found.");

            var medications = await _context.Medication
                .AsNoTracking()
                .Select(m => new MedicationDropdownItem
                {
                    Value = m.MedicationID,
                    Text = m.Name,
                    Schedule = m.Schedule
                })
                .ToListAsync();

            var patient = await _context.Patients
                .Include(p => p.Allergies)
                .FirstOrDefaultAsync(p => p.PatientID == patientId);

            var vm = new MedicationAdministrationViewModel
            {
                PatientId = patientId,
                Patient = patient,
                AdministeredBy = role,
                UserRole = role,
                MedicationList = medications
            };

            return View(vm);
        }

        // POST: Administer medication (No restrictions for Nursing Sister)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NursingSisterAdministerMedsCreate(MedicationAdministrationViewModel model)
        {
            var role = NursingSisterGetCurrentUserRole();
            if (string.IsNullOrEmpty(role)) return Unauthorized("User role not found.");

            if (!ModelState.IsValid)
            {
                model.MedicationList = await NursingSisterAdministerMedsGetMedicationsForDropdown(role);
                return View(model);
            }

            var medication = await _context.Medication
                .AsNoTracking()
                .SingleOrDefaultAsync(m => m.MedicationID == model.MedicationId);

            if (medication == null)
            {
                ModelState.AddModelError("MedicationId", "Medication not found.");
                model.MedicationList = await NursingSisterAdministerMedsGetMedicationsForDropdown(role);
                return View(model);
            }

            var administration = new MedicationAdministration
            {
                PatientId = model.PatientId,
                MedicationId = medication.MedicationID,
                AdministeredBy = role,
                DateAdministered = DateTime.Now,
                Dose = model.Dose,
                Route = model.Route,
                Notes = model.Notes
            };

            _context.MedicationAdministrations.Add(administration);
            await _context.SaveChangesAsync();

            TempData["Message"] = $"✅ Medication '{medication.Name}' administered successfully.";
            return RedirectToAction("NursingSisterAdministerMedsDetails", new { patientId = model.PatientId });
        }

        private async Task<List<MedicationDropdownItem>> NursingSisterAdministerMedsGetMedicationsForDropdown(string role)
        {
            return await _context.Medication
                .AsNoTracking()
                .Select(m => new MedicationDropdownItem
                {
                    Value = m.MedicationID,
                    Text = m.Name,
                    Schedule = m.Schedule
                })
                .ToListAsync();
        }

        // ================= Vitals, Treatments, Doctor Advice, Patients =================
        //Record Vitals
        // ========== LIST ALL PATIENTS ==========
        public async Task<IActionResult> NursingSisterRecordVitalsIndex(string searchString)
        {
            var patients = from p in _context.Patients
                           select p;

            if (!string.IsNullOrEmpty(searchString))
            {
                patients = patients.Where(p => p.FirstName.Contains(searchString));
            }

            // For action buttons in view (like "Record Vitals")
            ViewBag.ShowActions = true;

            return View(await patients.ToListAsync());
        }

        // ========== RECORD VITALS ==========
        public IActionResult NursingSisterRecordVitals(int patientId)
        {
            var patient = _context.Patients.Find(patientId);
            if (patient == null) return NotFound();

            var vitals = _context.VitalRecords
                .Where(v => v.PatientId == patientId && !v.IsDeleted)
                .OrderByDescending(v => v.Timestamp)
                .ToList();

            ViewBag.Patient = patient;
            ViewBag.NewRecord = new VitalRecord
            {
                PatientId = patientId,
                RecordedBy = User.Identity?.Name
            };

            return View(vitals);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult NursingSisterRecordVitalsAdd(VitalRecord record)
        {
            if (ModelState.IsValid)
            {
                record.Timestamp = DateTime.Now;
                record.RecordedBy ??= User.Identity?.Name;
                record.IsDeleted = false;

                _context.VitalRecords.Add(record);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "✅ Vital record added successfully.";
                return RedirectToAction("NursingSisterRecordVitals", new { patientId = record.PatientId });
            }

            TempData["ErrorMessage"] = "⚠️ Failed to add vital record.";
            return RedirectToAction("NursingSisterRecordVitals", new { patientId = record.PatientId });
        }

        // ========== VIEW VITAL HISTORY ==========
        public IActionResult NursingSisterRecordVitalsDetails(int patientId)
        {
            var patient = _context.Patients.Find(patientId);
            if (patient == null) return NotFound();

            var vitals = _context.VitalRecords
                .Where(v => v.PatientId == patientId && !v.IsDeleted)
                .OrderByDescending(v => v.Timestamp)
                .ToList();

            ViewBag.Patient = patient;
            return View(vitals);
        }

        // ========== EDIT ==========
        public IActionResult NursingSisterRecordVitalsEdit(int id)
        {
            var record = _context.VitalRecords.Find(id);
            if (record == null || record.IsDeleted) return NotFound();

            return View(record);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult NursingSisterRecordVitalsEdit(VitalRecord record)
        {
            if (ModelState.IsValid)
            {
                record.RecordedBy ??= User.Identity?.Name;
                _context.VitalRecords.Update(record);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "✅ Vital record updated.";
                return RedirectToAction("NursingSisterRecordVitals", new { patientId = record.PatientId });
            }

            TempData["ErrorMessage"] = "⚠️ Failed to update vital record.";
            return View(record);
        }

        // ========== SOFT DELETE ==========
        public IActionResult NursingSisterRecordVitalsDelete(int id)
        {
            var record = _context.VitalRecords.Find(id);
            if (record == null || record.IsDeleted) return NotFound();

            return View(record);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult NursingSisterRecordVitalsSoftDeleteAjax(int id)
        {
            var record = _context.VitalRecords.FirstOrDefault(r => r.VitalRecordId == id);

            if (record == null)
            {
                return Json(new { success = false, message = "Record not found." });
            }

            record.IsDeleted = true; // soft delete
            _context.SaveChanges();

            return Json(new { success = true });
        }

        public IActionResult NursingSisterRecordVitalsProfile(int patientId)
        {
            var patient = _context.Patients
                .Include(p => p.Vitals)  // matches your Patients model
                .FirstOrDefault(p => p.PatientID == patientId);

            if (patient == null)
                return NotFound();

            return View(patient);
        }
        //END==================================================================================================================
        //TREATMENT

        // GET: /Treatment
        public async Task<IActionResult> NursingSisterTreatmentIndex(string searchString)
        {
            var patients = _context.Patients
                                   .Include(p => p.Treatments) // load treatment history
                                   .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                patients = patients.Where(p => p.FirstName!.Contains(searchString));
            }

            return View(await patients.ToListAsync());
        }


        // GET: /Treatment/Add?patientId=1
        public async Task<IActionResult> NursingSisterTreatmentAdd(int patientId)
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

        // POST: /Treatment/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NursingSisterTreatmentAdd(Treatment treatment)
        {
            if (!ModelState.IsValid)
            {
                var patient = await _context.Patients.FindAsync(treatment.PatientID);
                ViewBag.Patient = patient;
                return View(treatment);
            }

            // Automatically assign the current nurse/doctor (replace with auth user)
            treatment.TreatedBy = User.Identity?.Name ?? "Unknown";

            _context.Treatments.Add(treatment);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Treatment saved successfully!";
            return RedirectToAction(nameof(NursingSisterTreatmentDetails), new { patientId = treatment.PatientID });
        }

        // GET: /Treatment/Details/1
        // Show all treatments for a patient
        public async Task<IActionResult> NursingSisterTreatmentDetails(int patientId)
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

        // GET: /Treatment/Edit/1
        public async Task<IActionResult> NursingSisterTreatmentEdit(int id)
        {
            var treatment = await _context.Treatments.FindAsync(id);
            if (treatment == null) return NotFound();

            var patient = await _context.Patients.FindAsync(treatment.PatientID);
            ViewBag.Patient = patient;

            return View(treatment);
        }

        // POST: /Treatment/Edit/1
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NursingSisterTreatmentEdit(Treatment treatment)
        {
            if (!ModelState.IsValid)
            {
                var patient = await _context.Patients.FindAsync(treatment.PatientID);
                ViewBag.Patient = patient;
                return View(treatment);
            }

            try
            {
                _context.Treatments.Update(treatment);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Treatment updated successfully!";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Treatments.Any(t => t.TreatmentID == treatment.TreatmentID))
                    return NotFound();
                throw;
            }

            return RedirectToAction(nameof(NursingSisterTreatmentDetails), new { patientId = treatment.PatientID });
        }
        //END=============================================================================================

        //DoctorAdvice

        // ✅ Nurses see all instructions (with optional patient search)
        public async Task<IActionResult> NursingSisterDoctorAdviceIndex(string? searchTerm)
        {
            var instructions = _context.DoctorInstructions
                .Include(d => d.Patient) // navigation property for patient info
                .Where(d => !d.IsDeleted) // exclude soft-deleted instructions
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();

                if (int.TryParse(searchTerm, out int patientId))
                {
                    instructions = instructions.Where(d => d.PatientId == patientId);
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

        // ✅ View details of a single instruction
        public async Task<IActionResult> NursingSisterDoctorAdviceDetails(int id)
        {
            var instruction = await _context.DoctorInstructions
                .Include(d => d.Patient)
                .FirstOrDefaultAsync(d => d.InstructionId == id && !d.IsDeleted);

            if (instruction == null) return NotFound();

            return View(instruction);
        }

        // ✅ Soft delete (nurses can't permanently delete)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NursingSisterDoctorAdviceDelete(int id)
        {
            var instruction = await _context.DoctorInstructions.FindAsync(id);
            if (instruction == null) return NotFound();

            instruction.IsDeleted = true;
            _context.Update(instruction);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Instruction deleted successfully.";
            return RedirectToAction(nameof(NursingSisterDoctorAdviceIndex));
        }

        // ✅ Nurses can mark instruction as completed
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NursingSisterDoctorAdviceMarkCompleted(int id)
        {
            var instruction = await _context.DoctorInstructions.FindAsync(id);
            if (instruction == null) return NotFound();

            instruction.Status = "Completed";
            _context.Update(instruction);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Instruction marked as completed.";
            return RedirectToAction(nameof(NursingSisterDoctorAdviceIndex));
        }

        // ✅ Request clarification from doctor (placeholder)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NursingSisterDoctorAdviceRequestClarification(int id)
        {
            var instruction = await _context.DoctorInstructions.FindAsync(id);
            if (instruction == null) return NotFound();

            // TODO: integrate with actual notification system
            TempData["Message"] = $"Doctor has been notified to clarify instruction #{id}.";

            return RedirectToAction(nameof(NursingSisterDoctorAdviceIndex));
        }
        //END=========================================================================================
        //PATIENTS
        // GET: /Patient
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

        // GET: /Patient/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var patient = await _context.Patients
                .FirstOrDefaultAsync(m => m.PatientID == id);

            if (patient == null)
                return NotFound();

            return View(patient);
        }

        // GET: /Patient/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Patient/Create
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

        // GET: /Patient/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var patient = await _context.Patients.FindAsync(id);
            if (patient == null)
                return NotFound();

            return View(patient);
        }

        // POST: /Patient/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PatientId,FullName,DateOfBirth,Gender")] Patient patient)
        {
            if (id != patient.PatientID)
                return NotFound();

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

        // GET: /Patient/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var patient = await _context.Patients
                .FirstOrDefaultAsync(m => m.PatientID == id);
            if (patient == null)
                return NotFound();

            return View(patient);
        }

        // POST: /Patient/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            _context.Patients.Remove(patient);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PatientExists(int id)
        {
            return _context.Patients.Any(e => e.PatientID == id);
        }
        // Just make sure to redirect Nursing Sister actions accordingly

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
