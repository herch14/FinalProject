using MediCore_SuperFinal.Data;
using MediCore_SuperFinal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace MediCore_SuperFinal.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Dashboard()
        {
            ViewBag.TotalUsers = _context.Users.Where(u => u.IsActive == true).Count();
            ViewBag.TotalWards = _context.Wards.Count();
            ViewBag.TotalRooms = _context.Rooms.Count();
            ViewBag.TotalBeds = _context.Beds.Count();
            return View();
        }

        public async Task<IActionResult> UsersList()
        {
            var users = await _context.Users.Where(u => u.IsActive == true).ToListAsync();
            return View(users);
        }

        public async Task<IActionResult> SearchUsers(string query)
        {
            var filteredUsers = await _context.Users
                .Where(u => u.Email.Contains(query) || u.Role.Contains(query))
                .ToListAsync();
            return View("UsersList", filteredUsers);
        }

        public IActionResult CreateUser()
        {
            ViewData["Roles"] = new List<string> { "Admin", "Doctor", "Ward-Admin", "Nurse", "Nursing-Sister", "Consumable-Manager", "Script-Manager" };
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUser(User user)
        {
            try
            {
                _context.Add(user);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(UsersList));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while creating the user: " + ex.Message);
            }
            ViewData["Roles"] = new List<string> { "Admin", "Doctor", "Ward-Admin", "Nurse", "Nursing-Sister", "Consumable-Manager", "Script-Manager" };
            return View(user);
        }

        public async Task<IActionResult> EditUser(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            ViewData["Roles"] = new List<string> { "Admin", "Doctor", "Ward-Admin", "Nurse", "Nursing-Sister", "Consumable-Manager", "Script-Manager" };
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(int id, User user)
        {
            if (id != user.UserID)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                return View(user);
            }
            try
            {
                _context.Update(user);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(UsersList));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Users.Any(e => e.UserID == id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while updating the user: " + ex.Message);
            }
            ViewData["Roles"] = new List<string> { "Admin", "Doctor", "Ward-Admin", "Nurse", "Nursing-Sister", "Consumable-Manager", "Script-Manager" };
            return View(user);
        }


        public async Task<IActionResult> DeleteUser(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var user = await _context.Users
                .FirstOrDefaultAsync(m => m.UserID == id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var users = await _context.Users.FindAsync(id);
            if (users != null)
            {
                users.IsActive = false;
                _context.Users.Update(users);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(UsersList));
        }

        //End of User Management

        public async Task<IActionResult> WardsList()
        {
            var wards = await _context.Wards.ToListAsync();
            return View(wards);
        }

        public async Task<IActionResult> SearchWards(string query)
        {
            var filteredWards = await _context.Wards
                .Where(w => w.WardName.Contains(query))
                .ToListAsync();
            return View("WardsList", filteredWards);

        }

        public IActionResult CreateWard()
        {
            ViewData["WardID"] = new SelectList(_context.Wards, "WardID", "WardName");
            ViewData["AvailableRooms"] = new SelectList(_context.Wards, "AvailableRooms", "AvailableRooms");
            ViewData["WardCapacity"] = new SelectList(_context.Wards, "Capacity", "Capacity");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateWard(Ward ward)
        {
            try
            {
                _context.Add(ward);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(WardsList));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while creating the ward: " + ex.Message);
            }
            ViewData["WardID"] = new SelectList(_context.Wards, "WardID", "WardName", ward.WardID);
            ViewData["AvailableRooms"] = new SelectList(_context.Wards, "AvailableRooms", "AvailableRooms", ward.AvailableRooms);
            ViewData["WardCapacity"] = new SelectList(_context.Wards, "Capacity", "Capacity", ward.Capacity);
            return View(ward);
        }

        public async Task<IActionResult> EditWard(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var ward = await _context.Wards.FindAsync(id);
            if (ward == null)
            {
                return NotFound();
            }
            ViewData["WardID"] = new SelectList(_context.Wards, "WardID", "WardName", ward.WardID);
            ViewData["AvailableRooms"] = new SelectList(_context.Wards, "AvailableRooms", "AvailableRooms", ward.AvailableRooms);
            ViewData["WardCapacity"] = new SelectList(_context.Wards, "Capacity", "Capacity", ward.Capacity);
            return View(ward);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditWard(int id, Ward ward)
        {
            if (id != ward.WardID)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                return View(ward);
            }
            try
            {
                _context.Update(ward);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(WardsList));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Wards.Any(e => e.WardID == id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while updating the ward: " + ex.Message);
            }
            ViewData["WardID"] = new SelectList(_context.Wards, "WardID", "WardName", ward.WardID);
            ViewData["AvailableRooms"] = new SelectList(_context.Wards, "AvailableRooms", "AvailableRooms", ward.AvailableRooms);
            ViewData["WardCapacity"] = new SelectList(_context.Wards, "Capacity", "Capacity", ward.Capacity);
            return View(ward);
        }

        //End of Ward Management

        public async Task<IActionResult> RoomsList()
        {
            var rooms = await _context.Rooms.Include(r => r.Ward).ToListAsync();
            return View(rooms);
        }

        public async Task<IActionResult> SearchRooms(string query)
        {
            var filteredRooms = await _context.Rooms
                .Include(r => r.Ward)
                .Where(r => r.RoomNumber.Contains(query) || r.Ward.WardName.Contains(query))
                .ToListAsync();
            return View("RoomsList", filteredRooms);
        }

        public IActionResult CreateRoom()
        {
            ViewData["WardID"] = new SelectList(_context.Wards, "WardID", "WardName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateRoom(Room room)
        {
            try
            {
                _context.Add(room);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(RoomsList));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while creating the room: " + ex.Message);
            }
            ViewData["WardID"] = new SelectList(_context.Wards, "WardID", "WardName", room.WardID);
            return View(room);
        }

        public async Task<IActionResult> EditRoom(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var room = await _context.Rooms.FindAsync(id);
            if (room == null)
            {
                return NotFound();
            }
            ViewData["WardID"] = new SelectList(_context.Wards, "WardID", "WardName", room.WardID);
            return View(room);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditRoom(int id, Room room)
        {
            if (id != room.RoomID)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                return View(room);
            }
            try
            {
                _context.Update(room);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(RoomsList));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Rooms.Any(e => e.RoomID == id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while updating the room: " + ex.Message);
            }
            ViewData["WardID"] = new SelectList(_context.Wards, "WardID", "WardName", room.WardID);
            return View(room);
        }

        //End of Room Management

        public async Task<IActionResult> BedsList(string? status)
        {
            var beds = await _context.Beds.Include(p => p.Room.Ward).Include(b => b.Room).ToListAsync();
            if (!string.IsNullOrEmpty(status))
            {
                if (status == "Available")
                {
                    beds = beds.Where(b => b.Available == true).ToList();
                }
                else if (status == "Occupied")
                {
                    beds = beds.Where(b => !b.Available == true).ToList();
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
        public IActionResult CreateBed()
        {
            ViewData["WardID"] = new SelectList(_context.Wards, "WardID", "WardName");
            ViewData["RoomID"] = new SelectList(_context.Rooms, "RoomID", "RoomNumber");
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateBed(Bed bed)
        {
            try
            {
                _context.Add(bed);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(BedsList));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while creating the bed: " + ex.Message);
            }
            ViewData["WardID"] = new SelectList(_context.Wards, "WardID", "WardName", bed.Room.WardID);
            ViewData["RoomID"] = new SelectList(_context.Rooms, "RoomID", "RoomNumber", bed.RoomID);
            return View(bed);
        }
        public async Task<IActionResult> EditBed(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var bed = await _context.Beds.FindAsync(id);
            if (bed == null)
            {
                return NotFound();
            }
            ViewData["WardID"] = new SelectList(_context.Wards, "WardID", "WardName", bed.Room.WardID);
            ViewData["RoomID"] = new SelectList(_context.Rooms, "RoomID", "RoomNumber", bed.RoomID);
            return View(bed);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditBed(int id, Bed bed)
        {
            if (id != bed.BedID)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                return View(bed);
            }
            try
            {
                _context.Update(bed);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(BedsList));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Beds.Any(e => e.BedID == id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while updating the bed: " + ex.Message);
            }
            ViewData["WardID"] = new SelectList(_context.Wards, "WardID", "WardName", bed.Room.WardID);
            ViewData["RoomID"] = new SelectList(_context.Rooms, "RoomID", "RoomNumber", bed.RoomID);
            return View(bed);
        }
        //End of Bed Management

        // Employee Management
        public async Task<IActionResult> EmployeeIndex(string? lastname, string? role, int? wardId, string? status)
        {
            var query = _context.Employees.Include(e => e.Ward).AsQueryable();

            if (!string.IsNullOrEmpty(lastname))
                query = query.Where(e => e.LastName.Contains(lastname));

            if (!string.IsNullOrEmpty(role))
                query = query.Where(e => e.Role == role);

            if (wardId.HasValue)
                query = query.Where(e => e.WardID == wardId.Value);


            // Filter by status (default to "active")
            if (string.IsNullOrEmpty(status))
                status = "active";

            if (status == "active")
                query = query.Where(e => e.isActive);
            else if (status == "inactive")
                query = query.Where(e => !e.isActive);
            // else "all" => no additional filter

            ViewBag.StatusFilter = status;
            ViewBag.WardList = new SelectList(_context.Wards, "WardID", "WardName");

            var employees = await query.OrderBy(e => e.LastName).ToListAsync();
            return View(employees);
        }


        public IActionResult CreateEmployee()
        {
            ViewBag.WardList = new SelectList(_context.Wards.ToList(), "WardID", "WardName");
            ViewBag.RoleList = new SelectList(new[] { "Admin", "Doctor", "Nurse", "Nursing-Sister", "Script Manager", "Stock Manager" });
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateEmployee(Employee employee)
        {

            try
            {
                _context.Add(employee);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Employee created successfully.";
                return RedirectToAction(nameof(EmployeeIndex));
            }
            catch (DbUpdateException)
            {
                //Log the error (uncomment ex variable name and write a log.)
                ModelState.AddModelError("", "Unable to save changes. " +
                    "Try again, and if the problem persists, " +
                    "see your system administrator.");
            }

            ViewBag.WardList = new SelectList(_context.Wards.ToList(), "WardID", "Name", employee.WardID);
            return View(employee);
        }

        [HttpGet]
        public async Task<IActionResult> EditEmp(int? id)
        {
            if (id == null) return NotFound();

            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();

            ViewBag.WardList = new SelectList(_context.Wards.ToList(), "WardID", "WardName", employee.WardID);
            ViewBag.RoleList = new SelectList(new[] { "Admin", "Doctor", "Nurse", "Nursing-Sister", "Script Manager", "Stock Manager" });
            return View(employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditEmp(int id, Employee employee)
        {
            if (id != employee.EmployeeID)
                return NotFound();

            try
            {
                _context.Update(employee);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Employee updated successfully.";
                return RedirectToAction(nameof(EmployeeIndex));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Employees.Any(p => p.EmployeeID == id))
                    return NotFound();
                else
                    throw;
            }

            ViewBag.WardList = new SelectList(_context.Wards, "WardID", "Name", employee.WardID);
            ViewBag.RoleList = new SelectList(new[] { "Admin", "Doctor", "Nurse", "Nursing-Sister", "Script Manager", "Stock Manager" });

            return View(employee);
        }

        [HttpGet]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = _context.Employees.Find(id);
            if (employee == null) return NotFound();
            return View(employee);
        }
		

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DeleteEmployeeCon(int id)
		{
			var employee = await _context.Employees.FindAsync(id);
			if (employee != null)
			{
				employee.isActive = false;
				_context.Employees.Update(employee);
				await _context.SaveChangesAsync();
			}
			return RedirectToAction(nameof(EmployeeIndex));
		}

		[HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();

            // Flip active/inactive status
            employee.isActive = !employee.isActive;
            _context.Update(employee);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Employee {(employee.isActive ? "activated" : "deactivated")} successfully.";
            return RedirectToAction(nameof(EmployeeIndex));
        }

        public IActionResult EmployeeDetails(int id)
        {
            var employee = _context.Employees.Include(e => e.Ward).FirstOrDefault(e => e.EmployeeID == id);
            if (employee == null) return NotFound();
            return View(employee);
        }
        //End of Employee Management

        //Conditions
        // GET: Conditions
        public async Task<IActionResult> ConditionsIndex(string searchstring)
        {
            var conditions = from c in _context.Conditions
                             select c;
            if (!string.IsNullOrEmpty(searchstring))
            {
                conditions = conditions.Where(c => c.Name.Contains(searchstring));
            }
            ViewBag.ShowActions = true;
            return View(await conditions.ToListAsync());
        }

        // GET: Conditions/Create
        public IActionResult ConditionsCreate()
        {
            return View();
        }

        // POST: Conditions/Create
        // POST: Conditions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConditionsCreate(Condition condition)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    condition.Status = "Active"; // default
                    condition.LastUpdated = DateTime.Now;
                    condition.LastUpdatedBy = User.Identity?.Name ?? "Admin";

                    _context.Conditions.Add(condition);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "✅ Condition record added successfully.";
                    return RedirectToAction(nameof(ConditionsIndex));
                }

                TempData["ErrorMessage"] = "⚠️ Please check input fields, something is invalid.";
                return View(condition);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"❌ Error saving condition: {ex.Message}";
                return View(condition);
            }
        }


        // GET: Conditions/Edit/5
        public async Task<IActionResult> ConditionsEdit(int? id)
        {
            if (id == null) return NotFound();

            var condition = await _context.Conditions.FindAsync(id);
            if (condition == null) return NotFound();

            return View(condition);
        }

        // POST: Conditions/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConditionsEdit(int id, Condition condition)
        {
            if (id != condition.ConditionId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    condition.LastUpdated = DateTime.Now;
                    condition.LastUpdatedBy = User.Identity?.Name ?? "Admin";

                    _context.Update(condition);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Conditions.Any(e => e.ConditionId == condition.ConditionId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(ConditionsIndex));
            }
            return View(condition);
        }

        // GET: Conditions/Details/5
        public async Task<IActionResult> ConditionsDetails(int? id)
        {
            if (id == null) return NotFound();

            var condition = await _context.Conditions
                .FirstOrDefaultAsync(m => m.ConditionId == id);

            if (condition == null) return NotFound();

            return View(condition);
        }

        // GET: Conditions/Delete/5
        public async Task<IActionResult> ConditionsDelete(int? id)
        {
            if (id == null) return NotFound();

            var condition = await _context.Conditions
                .FirstOrDefaultAsync(m => m.ConditionId == id);

            if (condition == null) return NotFound();

            return View(condition);
        }

        // POST: Conditions/Delete/5
        [HttpPost, ActionName("ConditionsDelete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConditionsDeleteConfirmed(int id)
        {
            var condition = await _context.Conditions.FindAsync(id);
            if (condition != null)
            {
                // Soft delete
                condition.Status = "Inactive";
                condition.LastUpdated = DateTime.Now;
                condition.LastUpdatedBy = User.Identity?.Name ?? "Admin";

                _context.Update(condition);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(ConditionsIndex));
        }
        // GET: condition/Activate/5
        public async Task<IActionResult> ConditionsActivate(int id)
        {
            var condition = await _context.Conditions.FindAsync(id);
            if (condition == null) return NotFound();

            condition.Status = "Active";
            condition.LastUpdated = DateTime.Now;
            condition.LastUpdatedBy = User.Identity?.Name ?? "Admin";

            _context.Update(condition);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "✅ Condition re-activated successfully.";
            return RedirectToAction(nameof(ConditionsIndex));
        }
        //End

        //Allergies
        // GET: Allergies
        public async Task<IActionResult> AllergiesIndex(string searchstring)
        {
            var allergyQuery = _context.Allergies.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchstring))
            {
                allergyQuery = allergyQuery.Where(a => a.Name.Contains(searchstring));
            }

            ViewBag.SearchString = searchstring;
            ViewBag.ShowActions = true;

            return View(await allergyQuery.OrderByDescending(a => a.LastUpdated).ToListAsync());
        }

        // GET: Allergies/Create
        public IActionResult AllergiesCreate() => View();

        // POST: Allergies/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AllergiesCreate(Allergy allergy)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "⚠️ Please check input fields, something is invalid.";
                return View(allergy);
            }

            try
            {
                allergy.Status = "Active";
                allergy.LastUpdated = DateTime.Now;
                allergy.LastUpdatedBy = User.Identity?.Name ?? "Admin";

                _context.Allergies.Add(allergy);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "✅ Allergy record added successfully.";
                return RedirectToAction(nameof(AllergiesIndex));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"❌ Error saving allergy: {ex.Message}";
                return View(allergy);
            }
        }

        // GET: Allergies/Edit/5
        public async Task<IActionResult> AllergiesEdit(int? id)
        {
            if (id == null) return NotFound();

            var allergy = await _context.Allergies.FindAsync(id);
            if (allergy == null) return NotFound();

            return View(allergy);
        }

        // POST: Allergies/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AllergiesEdit(int id, Allergy allergy)
        {
            if (id != allergy.AllergyId) return NotFound();

            if (!ModelState.IsValid) return View(allergy);

            try
            {
                allergy.LastUpdated = DateTime.Now;
                allergy.LastUpdatedBy = User.Identity?.Name ?? "Admin";

                _context.Update(allergy);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "✅ Allergy updated successfully.";
                return RedirectToAction(nameof(AllergiesIndex));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Allergies.Any(e => e.AllergyId == allergy.AllergyId))
                    return NotFound();
                else
                    throw;
            }
        }

        // GET: Allergies/Delete/5
        public async Task<IActionResult> AllergiesDelete(int? id)
        {
            if (id == null) return NotFound();

            var allergy = await _context.Allergies.FirstOrDefaultAsync(a => a.AllergyId == id);
            if (allergy == null) return NotFound();

            return View(allergy);
        }

        // POST: Allergies/Delete/5
        [HttpPost, ActionName("AllergiesDelete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AllergiesDeleteConfirmed(int id)
        {
            var allergy = await _context.Allergies.FindAsync(id);
            if (allergy == null)
            {
                TempData["ErrorMessage"] = "❌ Allergy not found.";
                return RedirectToAction(nameof(AllergiesIndex));
            }

            // Soft delete
            allergy.Status = "Inactive";
            allergy.LastUpdated = DateTime.Now;
            allergy.LastUpdatedBy = User.Identity?.Name ?? "Admin";

            _context.Update(allergy);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "🛑 Allergy deactivated successfully.";
            return RedirectToAction(nameof(AllergiesIndex));
        }


        // GET: Allergies/Details/5
        public async Task<IActionResult> AllergiesDetails(int? id)
        {
            if (id == null) return NotFound();

            var allergy = await _context.Allergies.FirstOrDefaultAsync(m => m.AllergyId == id);
            if (allergy == null) return NotFound();

            return View(allergy);
        }

        // GET: Allergies/Activate/5
        public async Task<IActionResult> AllergiesActivate(int id)
        {
            var allergy = await _context.Allergies.FindAsync(id);
            if (allergy == null) return NotFound();

            allergy.Status = "Active";
            allergy.LastUpdated = DateTime.Now;
            allergy.LastUpdatedBy = User.Identity?.Name ?? "Admin";

            _context.Update(allergy);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "✅ Allergy re-activated successfully.";
            return RedirectToAction(nameof(AllergiesIndex));
        }
        //END

        //Consumable
        // GET: AdminConsumables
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

        // GET: AdminConsumables/Details/5
        public async Task<IActionResult> ConsumablesViewDetails(int id)
        {
            var consumable = await _context.Consumables
                .Include(c => c.Ward)
                .Include(c => c.ConsumableRequests)
                .Include(c => c.ConsumableStockHistories)
                .FirstOrDefaultAsync(m => m.ConsumableID == id);

            if (consumable == null) return NotFound();

            return View(consumable);
        }

        // GET: AdminConsumables/Create
        public IActionResult ConsumablesCreate()
        {
            ViewBag.WardList = new SelectList(_context.Wards.ToList(), "WardID", "WardName");
            return View();
        }


        // POST: AdminConsumables/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConsumablesCreate(Consumable consumable)
        {
            if (ModelState.IsValid)
            {
                _context.Add(consumable);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Consumable created successfully.";
                return RedirectToAction(nameof(ConsumablesIndex));
            }
            ViewBag.WardList = new SelectList(_context.Wards.ToList(), "WardID", "WardName");
            return View(consumable);
        }

        // GET: AdminConsumables/Edit/5
        [HttpGet]
        public async Task<IActionResult> ConsumablesEdit(int id)
        {
            var consumable = await _context.Consumables.FindAsync(id);
            if (consumable == null) return NotFound();

            ViewBag.WardList = new SelectList(_context.Wards.OrderBy(w => w.WardName).ToList(), "WardID", "WardName", consumable.WardID);
            return View(consumable);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConsumablesEdit(int id, Consumable consumable)
        {
            if (id != consumable.ConsumableID) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(consumable);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Consumable updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Consumables.Any(e => e.ConsumableID == id))
                        return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(ConsumablesIndex));
            }

            ViewBag.WardList = new SelectList(_context.Wards.OrderBy(w => w.WardName).ToList(), "WardID", "WardName", consumable.WardID);
            return View(consumable);
        }

        // GET: AdminConsumables/Delete/5
        public async Task<IActionResult> ConsumablesDelete(int id)
        {
            var consumable = await _context.Consumables.FindAsync(id);
            if (consumable == null) return NotFound();
            return View(consumable);
        }
        
        [HttpPost]
        public async Task<IActionResult> ConfirmConsumablesDelete(int id)
        {
            var consumable = await _context.Consumables.FindAsync(id);
            
                if (consumable == null) return NotFound();

                _context.Consumables.Remove(consumable);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Medication deleted successfully.";
                return RedirectToAction(nameof(ConsumablesIndex));
            
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConsumablesToggleStatus(int id)
        {
            var consumable = await _context.Consumables.FindAsync(id);
            if (consumable != null)
            {
                consumable.IsActive = !consumable.IsActive; // flip the status
                _context.Update(consumable);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = consumable.IsActive
                    ? "Consumable activated successfully."
                    : "Consumable deactivated successfully.";
            }

            return RedirectToAction(nameof(ConsumablesIndex));
        }

        // POST: Adjust Stock (with history)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConsumablesAdjustStock(int id, int adjustment, string notes)
        {
            var consumable = await _context.Consumables.FindAsync(id);
            if (consumable == null) return NotFound();

            var history = new ConsumableStockHistory
            {
                ConsumableId = consumable.ConsumableID,
                PreviousQuantityOnHand = consumable.QuantityOnHand,
                NewQuantityOnHand = consumable.QuantityOnHand + adjustment,
                Notes = notes
            };

            consumable.QuantityOnHand += adjustment;

            _context.ConsumableStockHistories.Add(history);
            _context.Consumables.Update(consumable);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Stock adjusted successfully.";
            return RedirectToAction(nameof(ConsumablesViewDetails), new { id = consumable.ConsumableID });
        }

        // POST: Approve/Receive Consumable Request
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConsumablesMarkRequestReceived(int requestId)
        {
            var request = await _context.ConsumableRequests.FindAsync(requestId);
            if (request == null) return NotFound();

            request.IsReceived = true;
            request.DateReceived = DateTime.Now;

            _context.Update(request);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Request marked as received.";
            return RedirectToAction(nameof(ConsumablesViewDetails), new { id = request.ConsumableId });
        }

        // GET: AdminConsumables/History
        public async Task<IActionResult> ConsumablesGlobalHistory(string? name, DateTime? startDate, DateTime? endDate)
        {
            var consumableCreations = await _context.Consumables
                .Select(c => new ConsumableHistoryViewModel
                {
                    ActionType = "Created",
                    ConsumableName = c.Name,
                    Quantity = c.QuantityOnHand,
                    Notes = "Consumable created",
                    DoneBy = "admin@gmail.com ",
                    ActionDate = c.DateAdded
                })
                .ToListAsync();

            var consumableRequests = await _context.ConsumableRequests
                .Select(r => new ConsumableHistoryViewModel
                {
                    ActionType = "Requested",
                    ConsumableName = r.Consumable != null ? r.Consumable.Name : "Unknown",
                    Quantity = r.RequestedQuantity,
                    Notes = "Consumable requested",
                    DoneBy = r.RequestedById ?? "Unknown",
                    ActionDate = r.RequestDate
                })
                .ToListAsync();

            var consumableReceipts = await _context.ConsumableRequests
                .Where(r => r.IsReceived)
                .Select(r => new ConsumableHistoryViewModel
                {
                    ActionType = "Received",
                    ConsumableName = r.Consumable != null ? r.Consumable.Name : "Unknown",
                    Quantity = r.RequestedQuantity,
                    Notes = "Consumable received",
                    DoneBy = r.RequestedById ?? "Unknown",
                    ActionDate = r.DateReceived ?? r.RequestDate
                })
                .ToListAsync();

            var stockAdjustments = await _context.ConsumableStockHistories
                .Select(h => new ConsumableHistoryViewModel
                {
                    ActionType = "Stock Adjusted",
                    ConsumableName = h.Consumable != null ? h.Consumable.Name : "Unknown",
                    Quantity = h.NewQuantityOnHand - h.PreviousQuantityOnHand,
                    Notes = "Stock Update",
                    DoneBy = "admin@gmail.com",
                    ActionDate = h.ChangeDate
                })
                .ToListAsync();

            // Combine
            var history = consumableCreations
                .Concat(consumableRequests)
                .Concat(consumableReceipts)
                .Concat(stockAdjustments)
                .AsQueryable();

            // ✅ Apply filters
            if (!string.IsNullOrEmpty(name))
            {
                history = history.Where(h => h.ConsumableName.Contains(name, StringComparison.OrdinalIgnoreCase));
            }

            if (startDate.HasValue)
            {
                history = history.Where(h => h.ActionDate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                history = history.Where(h => h.ActionDate <= endDate.Value);
            }

            // Return filtered & sorted
            var result = history
                .OrderByDescending(h => h.ActionDate)
                .ToList();

            // Keep filters for UI
            ViewBag.NameFilter = name;
            ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");

            return View(result);
        }



        // GET: AdminConsumables/History
        public async Task<IActionResult> ConsumablesHistory(string? name, int? wardId)
        {
            var query = _context.Consumables
                .Include(c => c.Ward)
                .Include(c => c.ConsumableRequests)
                .AsQueryable();

            if (!string.IsNullOrEmpty(name))
            {
                query = query.Where(c => c.Name.Contains(name));
            }

            if (wardId.HasValue)
            {
                query = query.Where(c => c.WardID == wardId.Value);
            }

            ViewBag.NameFilter = name;
            ViewBag.WardList = new SelectList(_context.Wards, "WardID", "WardName", wardId);

            var consumables = await query.ToListAsync();

            var historyGroups = new List<ConsumableHistoryGroupViewModel>();

            foreach (var c in consumables)
            {
                var history = new List<ConsumableHistoryViewModel>();

                // Created
                history.Add(new ConsumableHistoryViewModel
                {
                    ActionType = "Created",
                    ConsumableName = c.Name,
                    Quantity = c.QuantityOnHand,
                    Notes = "Consumable created",
                    DoneBy = "admin@gmail.com",
                    ActionDate = c.DateAdded
                });

                // Requests
                foreach (var r in c.ConsumableRequests)
                {
                    history.Add(new ConsumableHistoryViewModel
                    {
                        ActionType = "Requested",
                        ConsumableName = c.Name,
                        Quantity = r.RequestedQuantity,
                        Notes = "Consumable requested",
                        DoneBy = r.RequestedById ?? "Unknown",
                        ActionDate = r.RequestDate
                    });

                    if (r.IsReceived && r.DateReceived.HasValue)
                    {
                        history.Add(new ConsumableHistoryViewModel
                        {
                            ActionType = "Received",
                            ConsumableName = c.Name,
                            Quantity = r.RequestedQuantity,
                            Notes = "Consumable received",
                            DoneBy = r.RequestedById ?? "Unknown",
                            ActionDate = r.DateReceived.Value
                        });
                    }
                }

                // Stock adjustments
                var adjustments = await _context.ConsumableStockHistories
                    .Where(h => h.ConsumableId == c.ConsumableID)
                    .ToListAsync();

                foreach (var h in adjustments)
                {
                    history.Add(new ConsumableHistoryViewModel
                    {
                        ActionType = "Stock Adjusted",
                        ConsumableName = c.Name,
                        Quantity = h.NewQuantityOnHand - h.PreviousQuantityOnHand,
                        Notes = h.Notes,
                        DoneBy = "admin@gmail.com",
                        ActionDate = h.ChangeDate
                    });
                }

                historyGroups.Add(new ConsumableHistoryGroupViewModel
                {
                    ConsumableName = c.Name,
                    History = history.OrderByDescending(h => h.ActionDate).ToList()
                });
            }

            return View(historyGroups);
        }

        //End of Consumable Management

        // GET: Medications
        public async Task<IActionResult> MedicationIndex(string? search)
        {
            var query = _context.Medication.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(m => m.Name.Contains(search) || m.GenericName.Contains(search));
            }

            var medications = await query.OrderBy(m => m.Name).ToListAsync();
            return View(medications);
        }

        // GET: Medications/Details/5
        public async Task<IActionResult> MedicationDetails(int? id)
        {
            if (id == null) return NotFound();

            var medication = await _context.Medication.FirstOrDefaultAsync(m => m.MedicationID == id);
            if (medication == null) return NotFound();

            return View(medication);
        }

        // GET: Medications/Create
        public IActionResult CreateMedication()
        {
            return View();
        }

        // POST: Medications/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateMedication(Medications medication)
        {
            if (ModelState.IsValid)
            {
                _context.Add(medication);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(MedicationIndex));
            }
            return View(medication);
        }

        // GET: Medications/Edit/5
        public async Task<IActionResult> EditMeds(int? id)
        {
            if (id == null) return NotFound();

            var medication = await _context.Medication.FindAsync(id);
            if (medication == null) return NotFound();

            return View(medication);
        }

        // POST: Medications/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditMeds(int id, Medications medication)
        {
            if (id != medication.MedicationID) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(medication);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Medication updated successfully.";
                    return RedirectToAction(nameof(MedicationIndex));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Medication.Any(e => e.MedicationID == medication.MedicationID))
                        return NotFound();
                    else
                        throw;
                }
            }
            return View(medication);
        }

        // GET: Medications/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var medication = await _context.Medication.FirstOrDefaultAsync(m => m.MedicationID == id);
            if (medication == null) return NotFound();

            return View(medication);
        }

        // POST: Medications/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteMedicationConfirmed(int id)
        {
            var medication = await _context.Medication.FindAsync(id);
            if (medication == null) return NotFound();

            _context.Medication.Remove(medication);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Medication deleted successfully.";
            return RedirectToAction(nameof(MedicationIndex));
        }

        // POST: Medications/AdjustStock
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdjustMedicationStock(int id, int adjustment, string notes)
        {
            var medication = await _context.Medication.FindAsync(id);
            if (medication == null) return NotFound();

            medication.QuantityOnHand += adjustment;
            if (!string.IsNullOrEmpty(notes))
            {
                medication.Notes = $"{medication.Notes} | Stock adjusted: {notes}";
            }

            _context.Update(medication);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Stock adjusted successfully.";
            return RedirectToAction(nameof(MedicationIndex), new { id });
        }
        //End of Medication Management

        // BusinessInfo
        public IActionResult BusinessInfoIndex()
        {
            var viewModel = new BusinessInfoViewModel();
            return View(viewModel); // <-- MUST pass the model
        }
        // END

    }
}
