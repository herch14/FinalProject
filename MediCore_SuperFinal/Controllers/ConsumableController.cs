using MediCore_SuperFinal.Data;
using MediCore_SuperFinal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MediCore_SuperFinal.Controllers
{
    [Authorize(Roles = "Consumable-Manager, Ward-Admin")]
    public class ConsumableController(ApplicationDbContext context) : Controller
    {
        //private readonly UserManager<IdentityUser> _userManager;
        private readonly ApplicationDbContext _context = context;

		// GET: /Consumables
		public async Task<IActionResult> Index()
		{
			// Populate Ward dropdown for the page
			ViewBag.WardList = new SelectList(await _context.Wards.ToListAsync(), "WardID", "WardName");

			// Get all consumables
			var all = await _context.Consumables
				.Include(c => c.ConsumableRequests)
				.Include(w => w.Ward)
				.OrderBy(c => c.Name)
				.ToListAsync();

			return View(all);
		}


		//GET: /Dashboard
		public async Task<IActionResult> ConsumableDashboard()
        {
            // Example consumable stats (adjust based on your entities)
            var totalConsumables = await _context.Consumables.CountAsync();

            var lowStock = await _context.Consumables
                .Where(c => c.QuantityOnHand <= c.ReorderLevel)
                .ToListAsync();

            var model = new ConsumableDashboardViewModel
            {
                TotalConsumables = totalConsumables,
                LowStockItems = lowStock
            };

            var consumablesToTakeStock = await _context.Consumables
                .Where(c => c.QuantityOnHand > c.ReorderLevel)
                .ToListAsync();
            model.ConsumablesToTakeStock = consumablesToTakeStock;

            return View(model);
        }
        // Notification for new requests
        [HttpGet]
        public async Task<JsonResult> GetNewRequests()
        {
            var newRequests = await _context.ConsumableRequests
                .Include(r => r.Consumable)
                .Include(r => r.Ward)
                .Where(r => !r.IsReceived) // only new/unprocessed requests
                .Select(r => new
                {
                    r.ConsumableRequestId,
                    ConsumableName = r.Consumable.Name,
                    RequestDate = r.RequestDate,
                    WardName = r.Ward.WardName,
                    RequestedBy = r.RequestedById,
                    Quantity = r.RequestedQuantity
                })
                .ToListAsync();

            return Json(newRequests);
        }

        // GET: /Consumables/FilterRequests
        public async Task<IActionResult> Requests(DateTime? startDate, DateTime? endDate, bool? isReceived)
        {
            var reqsQuery = _context.ConsumableRequests
                .Include(r => r.Consumable)
                .AsQueryable();

            // Filter by date range
            if (startDate.HasValue)
                reqsQuery = reqsQuery.Where(r => r.RequestDate >= startDate.Value);

            if (endDate.HasValue)
                reqsQuery = reqsQuery.Where(r => r.RequestDate <= endDate.Value);

            // Filter by received status
            if (isReceived.HasValue)
                reqsQuery = reqsQuery.Where(r => r.IsReceived == isReceived.Value);

            var reqs = await reqsQuery
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();

            return View(reqs);
        }

        // GET: /Consumables/RequestMore/5
        public async Task<IActionResult> RequestMore(int id)
        {
            var consumable = await _context.Consumables.FindAsync(id);
            if (consumable == null) return NotFound();

            return View(consumable);
        }

        // POST: /Consumables/RequestMore/5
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

            return RedirectToAction(nameof(Index));
        }

        // POST: /Consumables/ReceiveRequest/5
        [HttpPost]
        public async Task<IActionResult> ReceiveRequest(int requestId)
        {
            // Find the request
            var request = await _context.ConsumableRequests
                .Include(r => r.Consumable)
                .FirstOrDefaultAsync(r => r.ConsumableRequestId == requestId);

            if (request == null) return NotFound();

            var consumable = request.Consumable;
            if (consumable == null) return NotFound();

            // Store previous QOH
            int previousQoh = consumable.QuantityOnHand;

            // Update consumable stock
            consumable.QuantityOnHand += request.RequestedQuantity;

            // Update request
            request.IsReceived = true;
            request.DateReceived = DateTime.Now;

            // Record stock change
            //var userId = _userManager.GetUserId(User);
            var stockHistory = new ConsumableStockHistory
            {
                ConsumableId = consumable.ConsumableID,
                PreviousQuantityOnHand = previousQoh,
                NewQuantityOnHand = consumable.QuantityOnHand,
                ChangeDate = DateTime.UtcNow,
                User = User?.Identity?.Name,
                Notes = $"Added {request.RequestedQuantity} units"
            };

            _context.ConsumableStockHistories.Add(stockHistory);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Stock received: {request.RequestedQuantity} of {consumable.Name}.";

            return RedirectToAction("Requests");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteRequestConfirmed(int consumableRequestId)
        {
            var request = await _context.ConsumableRequests.FindAsync(consumableRequestId);
            if (request == null) return NotFound();

            _context.ConsumableRequests.Remove(request);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Request deleted successfully.";
            return RedirectToAction("Requests");
        }

        // POST: /Consumables/TakeStock (perform weekly stock take)
        [HttpPost]
        public async Task<IActionResult> TakeStock(int consumableId, int countedQuantity)
        {
            var c = await _context.Consumables.FindAsync(consumableId);
            if (c != null)
            {
                // Save previous QOH
                int previousQoh = c.QuantityOnHand;

                // Update the QuantityOnHand to the counted value
                c.QuantityOnHand = countedQuantity;

                //history entry
                //var userId = _userManager.GetUserId(User);
                var stockHistory = new ConsumableStockHistory
                {
                    ConsumableId = c.ConsumableID,
                    PreviousQuantityOnHand = previousQoh,
                    NewQuantityOnHand = countedQuantity,
                    ChangeDate = DateTime.UtcNow,
                    User = User?.Identity?.Name,

                };
                _context.ConsumableStockHistories.Add(stockHistory);
                _context.SaveChanges();

                TempData["SuccessMessage"] = $"Stock updated successfully for {c.Name}!";
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: /Consumables/StockHistory/5
        public async Task<IActionResult> StockHistory(string filter = "All", int? wardId = null)
        {
            DateTime fromDate = DateTime.MinValue;

            if (filter == "Month")
                fromDate = DateTime.Now.AddMonths(-1);
            else if (filter == "Year")
                fromDate = DateTime.Now.AddYears(-1);

            // Stock changes
            var stockHistoryQuery = _context.ConsumableStockHistories
                .Include(s => s.Consumable)
                .AsQueryable();

            if (filter != "All")
                stockHistoryQuery = stockHistoryQuery.Where(s => s.ChangeDate >= fromDate);

            var stockHistories = await stockHistoryQuery.ToListAsync();

            // Requests
            var requestQuery = _context.ConsumableRequests
                .Include(r => r.Consumable)
                .Include(r => r.Ward)
                .AsQueryable();

            if (filter != "All")
                requestQuery = requestQuery.Where(r => r.RequestDate >= fromDate);

            if (wardId.HasValue)
                requestQuery = requestQuery.Where(r => r.WardID == wardId.Value);

            var requests = await requestQuery.ToListAsync();

            // Stats
            var requestsPerWard = requests
                .GroupBy(r => r.Ward != null ? r.Ward.WardName : "Unknown")
                .ToDictionary(g => g.Key, g => g.Count());

            var topConsumables = requests
                .GroupBy(r => r.Consumable != null ? r.Consumable.Name : "Unknown")
                .ToDictionary(g => g.Key, g => g.Sum(r => r.RequestedQuantity));

            var vm = new ConsumableStockHistoryViewModel
            {
                StockHistories = stockHistories,
                Requests = requests,
                Filter = filter,
                WardId = wardId,
                RequestsPerWard = requestsPerWard,
                TopConsumables = topConsumables
            };

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> PrintStockHistory(string filter = "All", int? wardId = null)
        {
            // Start with all requests
            var requestsQuery = _context.ConsumableRequests
                .Include(r => r.Consumable)
                .Include(r => r.Ward)
                .AsQueryable();

            var stockHistoryQuery = _context.ConsumableStockHistories
                .Include(s => s.Consumable)
                .AsQueryable();

            // Apply filter for date range
            if (filter == "Month")
            {
                var monthAgo = DateTime.Now.AddMonths(-1);
                requestsQuery = requestsQuery.Where(r => r.RequestDate >= monthAgo);
                stockHistoryQuery = stockHistoryQuery.Where(s => s.ChangeDate >= monthAgo);
            }
            else if (filter == "Year")
            {
                var yearAgo = DateTime.Now.AddYears(-1);
                requestsQuery = requestsQuery.Where(r => r.RequestDate >= yearAgo);
                stockHistoryQuery = stockHistoryQuery.Where(s => s.ChangeDate >= yearAgo);
            }

            // Apply ward filter
            if (wardId.HasValue)
            {
                requestsQuery = requestsQuery.Where(r => r.WardID == wardId.Value);
            }

            // Execute the queries
            var requests = await requestsQuery
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();

            var stockHistories = await stockHistoryQuery
                .OrderByDescending(s => s.ChangeDate)
                .ToListAsync();

            // Compute statistics
            var requestsPerWard = requests
                .Where(r => r.Ward != null)
                .GroupBy(r => r.Ward.WardName)
                .ToDictionary(g => g.Key, g => g.Count());

            var topConsumables = requests
                .Where(r => r.Consumable != null)
                .GroupBy(r => r.Consumable.Name)
                .ToDictionary(g => g.Key, g => g.Sum(r => r.RequestedQuantity));

            // Build view model
            var model = new ConsumableStockHistoryViewModel
            {
                Requests = requests,
                StockHistories = stockHistories,
                RequestsPerWard = requestsPerWard,
                TopConsumables = topConsumables,
                Filter = filter,
                WardId = wardId
            };

            return View("StockHistoryPrint", model);
        }

        [HttpGet]
        public async Task<IActionResult> GetCalendarEvents()
        {
            var requests = await _context.ConsumableRequests
                .Include(r => r.Consumable)
                .Select(r => new
                {
                    title = $"Request: {r.Consumable.Name} ({r.RequestedQuantity})",
                    start = r.RequestDate.ToString("yyyy-MM-dd"),
                    color = r.IsReceived ? "#28a745" : "#ffc107" // green if received, yellow if pending
                })
                .ToListAsync();

            var stockHistory = await _context.ConsumableStockHistories
                .Include(h => h.Consumable)
                .Select(h => new
                {
                    title = $"Stock Take: {h.Consumable.Name} ({h.NewQuantityOnHand})",
                    start = h.ChangeDate.ToString("yyyy-MM-dd"),
                    color = "#007bff" // blue for stock takes
                })
                .ToListAsync();

            var events = requests.Concat(stockHistory);
            return Json(events);
        }


        
        public async Task<IActionResult> Search(string? name, int? wardId, bool? lowStock)
        {
            var query = _context.Consumables.Include(w => w.Ward).AsQueryable();

			if (!string.IsNullOrEmpty(name))
			{
				query = query.Where(c => c.Name.Contains(name));
			}

			if (wardId.HasValue)
			{
				query = query.Where(c => c.WardID == wardId.Value);
			}

			if (lowStock.HasValue && lowStock.Value)
            {
                query = query.Where(c => c.QuantityOnHand <= c.ReorderLevel);
            }

			ViewBag.NameFilter = name;
			ViewBag.WardList = new SelectList(_context.Wards.ToList(), "WardID", "WardName", wardId);
			ViewBag.LowStock = lowStock;

			var results = await query.OrderBy(c => c.Name).ToListAsync();

            
            return View("Index", results);
        }
    }
}
