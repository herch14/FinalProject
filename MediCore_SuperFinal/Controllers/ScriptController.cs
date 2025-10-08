using MediCore_SuperFinal.Data;
using MediCore_SuperFinal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;


namespace MediCore_SuperFinal.Controllers
{
    [Authorize(Roles = "Script-Manager")]
    public class ScriptController(ApplicationDbContext context) : Controller
    {
        private readonly ApplicationDbContext _context = context;

        // View new scripts
        public async Task<IActionResult> Index()
        {
            var scripts = await _context.Prescriptions
                .Include(p => p.Patient)
                .Include(d => d.Doctor)
                .Include(m => m.Medication)
                .Where(p => p.Status == ScriptStatus.New)
                .ToListAsync();
            if (!scripts.Any(s => s.Status != ScriptStatus.Verified))
            {
                TempData["SuccessMessage"] = "All scripts have been successfully processed and verified!!";
            }

            return View(scripts);
        }

        //GET:/Dashboard/Stats
        public async Task<IActionResult> ScriptDashboard()
        {
            // Count for total scripts
            var totalScriptsCount = await _context.Prescriptions.CountAsync();

            // Lists for tables
            var processedScriptsList = await _context.Prescriptions
                .Include(p => p.Patient)
                .Include(p => p.Doctor)
                .Include(p => p.Medication)
                .Where(p => p.Status == ScriptStatus.ForwardedToPharmacy ||
                            p.Status == ScriptStatus.ReceivedFromPharmacy ||
                            p.Status == ScriptStatus.Verified)
                .OrderByDescending(p => p.DatePrescribed)
                .ToListAsync();

            var unverifiedScriptsList = await _context.Prescriptions
                .Include(p => p.Patient)
                .Include(p => p.Doctor)
                .Include(p => p.Medication)
                .Where(p => p.Status == ScriptStatus.ReceivedFromPharmacy &&
                            p.Status != ScriptStatus.Verified)
                .OrderByDescending(p => p.DatePrescribed)
                .ToListAsync();

            var newScriptsList = await _context.Prescriptions
                .Include(p => p.Patient)
                .Include(p => p.Doctor)
                .Include(p => p.Medication)
                .Where(p => p.Status == ScriptStatus.New)
                .OrderByDescending(p => p.DatePrescribed)
                .ToListAsync();

            var model = new DashboardViewModel
            {
                TotalScriptsCount = totalScriptsCount,
                ProcessedScriptsCount = processedScriptsList.Count,
                UnverifiedScriptsCount = unverifiedScriptsList.Count,
                ProcessedScriptsList = processedScriptsList,
                UnverifiedScriptsList = unverifiedScriptsList,
                NewScripts = newScriptsList
            };

            return View(model);
        }

        // Notification for new requests
        [HttpGet]
        public async Task<JsonResult> GetNewScripts()
        {
            var newScripts = await _context.Prescriptions
                .Include(p => p.Doctor)
                .Include(p => p.Patient)
                .Include(p => p.Medication)
                .Where(p => p.Status == ScriptStatus.New)
                .OrderByDescending(p => p.DatePrescribed)
                .Select(p => new
                {
                    p.PrescriptionId,
                    DoctorName = p.Doctor != null ? (p.Doctor.Name + " " + p.Doctor.Surname) : "Unknown Doctor",
                    PatientName = p.Patient != null ? (p.Patient.FirstName + " " + p.Patient.LastName) : "Unknown Patient",
                    Medication = p.Medication != null ? p.Medication.Name : "Unknown Medication", // adjust to your Medications model
                    DateWritten = p.DatePrescribed
                })
                .ToListAsync();

            return Json(newScripts);
        }



        [HttpPost]
        public async Task<IActionResult> Forward(int id)
        {
            var script = await _context.Prescriptions.FindAsync(id);
            if (script == null) return NotFound();

            script.Status = ScriptStatus.ForwardedToPharmacy;
            script.DateForwarded = DateTime.Now;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Script #{id} forwarded to pharmacy successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Receive(int id)
        {
            var script = await _context.Prescriptions.FindAsync(id);
            if (script == null) return NotFound();

            script.Status = ScriptStatus.ReceivedFromPharmacy;
            script.DateReceived = DateTime.Now;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Script #{id} Received from pharmacy successfully.";

            return RedirectToAction(nameof(Verify));
        }

        [HttpGet]
        public async Task<IActionResult> Verify()
        {
            var scriptsToVerify = await _context.Prescriptions
                .Include(p => p.Patient)
                .Include(p => p.Doctor)
                .Include(p => p.Medication)
                .Where(p => p.Status == ScriptStatus.ForwardedToPharmacy
                        || p.Status == ScriptStatus.ReceivedFromPharmacy)
                .ToListAsync();



            return View(scriptsToVerify);
        }

        // GET: View details of a single script
        [HttpGet]
        public async Task<IActionResult> VerifyDetails(int id)
        {
            var script = await _context.Prescriptions
                .Include(p => p.Patient)
                .Include(p => p.Doctor)
                .Include(p => p.Medication)
                .FirstOrDefaultAsync(p => p.PrescriptionId == id);

            if (script == null) return NotFound();

            var model = new VerifyViewModel
            {
                Original = script,
                Received = script
            };

            return View(model);
        }

        // POST: Confirm verification
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmVerify(int Id)
        {
            var prescription = await _context.Prescriptions.FindAsync(Id);
            if (prescription == null) return NotFound();

            prescription.Status = ScriptStatus.Verified;
            prescription.DateVerified = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Prescription #{Id} has been successfully verified.";

            return RedirectToAction("Verify"); // Back to the list
        }

        // View history of received and processed scripts
        public async Task<IActionResult> History(string? status, DateTime? startDate, DateTime? endDate)
        {
            var query = _context.Prescriptions
                .Include(p => p.Patient)
                .Include(p => p.Doctor)
                .Include(p => p.Medication)
                .AsQueryable();  // start with everything

            // Parse status if given
            if (!string.IsNullOrEmpty(status) && Enum.TryParse<ScriptStatus>(status, out var parsedStatus))
            {
                query = query.Where(p => p.Status == parsedStatus);
            }
            else
            {
                // Default: only show Forwarded, Received, Verified (your original logic)
                query = query.Where(p => p.Status == ScriptStatus.ReceivedFromPharmacy
                                      || p.Status == ScriptStatus.Verified
                                      || p.Status == ScriptStatus.ForwardedToPharmacy);
            }

            // Date filters
            if (startDate.HasValue)
                query = query.Where(p => p.DatePrescribed >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(p => p.DatePrescribed <= endDate.Value);

            var scripts = await query
                .OrderByDescending(p => p.DatePrescribed)
                .ToListAsync();

            return View(scripts);
        }


        [HttpGet]
        public async Task<IActionResult> PrintScriptHistory(DateTime? startDate, DateTime? endDate, string status = "")
        {
            // Start building query
            var query = _context.Prescriptions
                .Include(p => p.Patient)
                .Include(p => p.Doctor)
                .Include(p => p.Medication)
                .AsQueryable();

            // Apply filters
            if (startDate.HasValue)
                query = query.Where(p => p.DatePrescribed >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(p => p.DatePrescribed <= endDate.Value);

            if (!string.IsNullOrEmpty(status))
            {
                if (Enum.TryParse<ScriptStatus>(status, out var parsedStatus))
                    query = query.Where(p => p.Status == parsedStatus);
            }

            // Fetch filtered data
            var prescriptions = await query
                .OrderByDescending(p => p.DatePrescribed)
                .ToListAsync();

            // Pass filters to the view via ViewBag for re-display
            ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");
            ViewBag.Status = status;

            // Return to printable view
            return View("PrintScriptHistory", prescriptions);
        }


        // Search scripts by optional status and date range
        public async Task<IActionResult> Search(ScriptStatus? status, DateTime? startDate, DateTime? endDate)
        {
            var query = _context.Prescriptions
                .Include(p => p.Patient)
                .Include(p => p.Doctor)
                .Include(p => p.Medication)
                .AsQueryable();

            if (status.HasValue)
                query = query.Where(p => p.Status == status.Value);

            if (startDate.HasValue)
                query = query.Where(p => p.DatePrescribed >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(p => p.DatePrescribed <= endDate.Value);

            var results = await query
                .Select(p => new Prescription
                {
                    PrescriptionId = p.PrescriptionId,
                    PatientID = p.PatientID,
                    //Patient = p.Patient.FullName,
                    //Age = p.Patient != null ? DateTime.Now.Year - p.Patient.DateOfBirth.Year : 0,
                    DoctorID = p.DoctorID,
                    MedicationID = p.MedicationID, // Populate from your real medication source
                })
                .ToListAsync();

            return View("Index", results);
        }
    }
}
