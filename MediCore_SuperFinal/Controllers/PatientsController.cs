using MediCore_SuperFinal.Data;
using MediCore_SuperFinal.Models;
using MediCore_SuperFinal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace MediCore_SuperFinal.Controllers
{
    [Authorize(Roles ="Ward-Admin")]
    public class PatientsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PatientsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Patients
        [HttpGet]
        public async Task<IActionResult> Index(string searchString)
        {
            var patients = _context.Patients
                .Where(p => p.isActive == true)
                .Include(p => p.Bed)
                .ThenInclude(p => p.Room)
                .ThenInclude(p => p.Ward)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                patients = patients.Where(p =>
                    p.FirstName.Contains(searchString) ||
                    p.LastName.Contains(searchString) ||
                    p.Email.Contains(searchString));
            }

            return View(await patients.ToListAsync());
        }

        // GET: Patients/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var patient = await _context.Patients
                .Include(p => p.Bed)
                .ThenInclude(p => p.Room)
                .ThenInclude(p => p.Ward)
                .FirstOrDefaultAsync(m => m.PatientID == id);

            if (patient == null) return NotFound();

            return View(patient);
        }

        // GET: Patients/Create
        public IActionResult Create()
        {
            var patient = new Patient
            {
                HasMedicalAid = false,
                MedicalAid = null
            };

            // Pass the patient to the view
            ViewData["WardID"] = new SelectList(_context.Wards, "WardID", "WardName");
            ViewData["RoomID"] = new SelectList(_context.Rooms, "RoomID", "RoomNumber");

            return View(patient);
        }

        // POST: Patients/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Patient patient)
        {
            if (!ModelState.IsValid)
            {
                ViewData["WardID"] = new SelectList(_context.Wards, "WardID", "WardName", patient.WardID);
                ViewData["RoomID"] = new SelectList(_context.Rooms, "RoomID", "RoomNumber", patient.RoomID);
                return View(patient);
            }

            if (!patient.HasMedicalAid)
            {
                patient.MedicalAid = null;
            }

            try
            {
                _context.Add(patient);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                ModelState.AddModelError("", "An error occurred while saving the patient: " + ex.Message);
            }

            ViewData["WardID"] = new SelectList(_context.Wards, "WardID", "WardName", patient.WardID);
            ViewData["RoomID"] = new SelectList(_context.Rooms, "RoomID", "RoomNumber", patient.RoomID);
            return View(patient);
        }

        // GET: Patients/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var patient = await _context.Patients.FindAsync(id);
            if (patient == null) return NotFound();

            ViewData["WardID"] = new SelectList(_context.Wards, "WardID", "WardName", patient.WardID);
            ViewData["RoomID"] = new SelectList(_context.Rooms, "RoomID", "RoomNumber", patient.RoomID);

            return View(patient);
        }

        // POST: Patients/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Patient patient)
        {
            if (id != patient.PatientID) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewData["WardID"] = new SelectList(_context.Wards, "WardID", "WardName", patient.WardID);
                ViewData["RoomID"] = new SelectList(_context.Rooms, "RoomID", "RoomNumber", patient.RoomID);
                return View(patient);
            }

            try
            {
                if (!patient.HasMedicalAid)
                {
                    patient.MedicalAid = null;
                }

                _context.Update(patient);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Patients.Any(e => e.PatientID == patient.PatientID))
                {
                    return NotFound();
                }
                else
                {
                    ModelState.AddModelError("", "Unable to save changes due to concurrency issues.");
                }
            }
            catch (DbUpdateException ex)
            {
                ModelState.AddModelError("", "An error occurred while updating the patient: " + ex.Message);
            }

            ViewData["WardID"] = new SelectList(_context.Wards, "WardID", "WardName", patient.WardID);
            ViewData["RoomID"] = new SelectList(_context.Rooms, "RoomID", "RoomNumber", patient.RoomID);

            return View(patient);
        }

        public async Task<IActionResult> Discharge(int? id)
        {
            if (id == null) return NotFound();

            var patient = await _context.Patients
                .Include(p => p.Bed)
                .ThenInclude(p => p.Room)
                .ThenInclude(p => p.Ward)
                .FirstOrDefaultAsync(m => m.PatientID == id);

            if (patient == null) return NotFound();

            return View(patient);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Discharge(int id, string reason)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient != null)
            {
                // Free the bed if assigned
                if (patient.BedID.HasValue)
                {
                    var bed = await _context.Beds.FindAsync(patient.BedID.Value);
                    if (bed != null)
                    {
                        bed.Available = true;
                        _context.Update(bed);
                    }
                }

                // Mark patient as discharged
                patient.isActive = false;
                patient.DischargeDate = DateTime.Now;
                patient.DischargeReason = reason;
                patient.DischargedBy = User.Identity?.Name; // logs which staff discharged them

                _context.Update(patient);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }


        public IActionResult AssignPatient(int bedId)
        {
            var bed = _context.Beds
                .Include(b => b.Room)
                .ThenInclude(b => b.Ward)
                .FirstOrDefault(b => b.BedID == bedId);

            if (bed == null || !bed.Available)
            {
                return NotFound(new { Message = "Bed is Unavailable" });
            }

            var patients = _context.Patients
                .Where(p => p.BedID == null)
                .Select(p => new SelectListItem
                {
                    Value = p.PatientID.ToString(),
                    Text = p.FirstName + " " + p.LastName
                }).ToList();

            var model = new AssignPatientViewModel
            {
                BedID = bed.BedID,
                WardName = bed.Room.Ward.WardName,
                RoomNumber = bed.Room.RoomNumber,
                Patients = patients
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AssignPatientConfirm(AssignPatientViewModel model)
        {
            var bed = _context.Beds.Find(model.BedID);
            var patient = _context.Patients.Find(model.PatientID);

            if (bed == null || patient == null || !bed.Available)
            {
                return NotFound(new { Message = "Bed or Patient not found or Bed is Unavailable" });
            }

            bed.Available = false;
            patient.BedID = bed.BedID;

            _context.Update(bed);
            _context.SaveChanges();


            return RedirectToAction("BedsList", "WardAdmin");
        }

        public IActionResult Transfer(int id)
        {
            var patient = _context.Patients
                .Include(p => p.Bed)
                .Include(p => p.Ward)
                .FirstOrDefault(p => p.PatientID == id);

            if (patient == null) return NotFound();

            // Pass wards for dropdown
            ViewData["AvailableWards"] = new SelectList(_context.Wards, "WardID", "WardName");

            return View(patient);
        }

        [HttpGet]
        public JsonResult GetBedsByWard(int wardId)
        {
            var beds = _context.Beds
                .Where(b => b.Room.WardID == wardId && b.Available == true)
                .Select(b => new { b.BedID, b.BedNumber })
                .ToList();

            return Json(beds);
        }

        // POST: Patients/Transfer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult TransferConfirmed(int patientId, int? toWardId, int? toBedId, string reason)
        {
            var patient = _context.Patients
                .Include(p => p.Bed)
                .Include(p => p.Ward)
                .FirstOrDefault(p => p.PatientID == patientId);

            if (patient == null) return NotFound();

            Ward? oldWard = patient.Ward;
            Bed? oldBed = patient.Bed;

            // free old bed
            if (oldBed != null)
            {
                oldBed.Available = true;
                patient.BedID = null; // temporarily remove bed assignment
            }

            // update ward
            if (toWardId.HasValue)
            {
                patient.WardID = toWardId.Value;
            }

            // update bed if specified
            Bed? newBed = null;
            if (toBedId.HasValue)
            {
                newBed = _context.Beds.FirstOrDefault(b => b.BedID == toBedId.Value);
                if (newBed != null)
                {
                    newBed.Available = false;
                    patient.BedID = newBed.BedID;
                }
            }

            // log transfer
            var transfer = new PatientTransfer
            {
                PatientID = patient.PatientID,
                FromWardID = oldWard?.WardID,
                ToWardID = toWardId,
                FromBedID = oldBed?.BedID,
                ToBedID = toBedId,
                Reason = reason
            };

            _context.PatientTransfers.Add(transfer);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
        public IActionResult PrintList()
        {
            var patients = _context.Patients
                .Include(p => p.Ward)
                .Include(p => p.Bed)
                .OrderBy(p => p.LastName)
                .ToList();

            return View(patients);
        }

        // GET: Patients/PrintDetails/5
        public async Task<IActionResult> PrintDetails(int? id)
        {
            if (id == null) return NotFound();

            var patient = await _context.Patients
                .Include(p => p.Bed)
                .ThenInclude(b => b.Room)
                .ThenInclude(r => r.Ward)
                .FirstOrDefaultAsync(m => m.PatientID == id);

            if (patient == null) return NotFound();

            return View(patient);
        }


    }
}
