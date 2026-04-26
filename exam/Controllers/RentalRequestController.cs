
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using exam.Data;
using exam.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace exam.Controllers
{
    [Authorize]
    public class RentalRequestsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<User> _userManager;
        private readonly ILogger<RentalRequestsController> _logger;

        public RentalRequestsController(ApplicationDbContext db, UserManager<User> userManager, ILogger<RentalRequestsController> logger)
        {
            _db = db;
            _userManager = userManager;
            _logger = logger;
        }

        // GET: /RentalRequests
        // Admin sees all requests; regular users see only their own.
        public async Task<IActionResult> Index()
        {
            if (User.IsInRole("Admin"))
            {
                var allRequests = await _db.RentalRequests
                    .Include(r => r.User)
                    .Include(r => r.Items).ThenInclude(i => i.Equipment)
                    .AsNoTracking()
                    .OrderByDescending(r => r.StartDate)
                    .ToListAsync();
                return View(allRequests);
            }

            var user = await _userManager.GetUserAsync(User) ?? throw new InvalidOperationException("User not found");
            var requests = await _db.RentalRequests
                .Where(r => r.UserId == user.Id)
                .Include(r => r.Items).ThenInclude(i => i.Equipment)
                .AsNoTracking()
                .OrderByDescending(r => r.StartDate)
                .ToListAsync();

            return View(requests);
        }

        // GET: /RentalRequests/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return BadRequest();

            var request = await _db.RentalRequests
                .Include(r => r.User)
                .Include(r => r.Items).ThenInclude(i => i.Equipment)
                .FirstOrDefaultAsync(r => r.Id == id.Value);

            if (request == null) return NotFound();

            var currentUser = await _userManager.GetUserAsync(User);
            if (!User.IsInRole("Admin") && request.UserId != currentUser?.Id)
                return Forbid();

            return View(request);
        }

        // GET: /RentalRequests/Create
        public async Task<IActionResult> Create()
        {
            var equipments = await _db.Equipments
                .AsNoTracking()
                .OrderBy(e => e.Name)
                .ToListAsync();

            var vm = new CreateRentalRequestViewModel
            {
                StartDate = DateTime.Today.AddDays(1),
                EndDate = DateTime.Today.AddDays(2),
                AvailableEquipments = equipments
            };

            return View(vm);
        }

        // POST: /RentalRequests/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateRentalRequestViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.AvailableEquipments = await _db.Equipments.AsNoTracking().OrderBy(e => e.Name).ToListAsync();
                return View(model);
            }

            // Validate items: at least one item with quantity >= 1
            var validItems = model.Items?.Where(i => i.Quantity >= 1).ToList() ?? new List<EquipmentItemModel>();
            if (!validItems.Any())
            {
                ModelState.AddModelError("", "Please select at least one equipment item with quantity >= 1.");
                model.AvailableEquipments = await _db.Equipments.AsNoTracking().OrderBy(e => e.Name).ToListAsync();
                return View(model);
            }

            if (model.EndDate < model.StartDate)
            {
                ModelState.AddModelError(nameof(model.EndDate), "End date must be on or after start date.");
                model.AvailableEquipments = await _db.Equipments.AsNoTracking().OrderBy(e => e.Name).ToListAsync();
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User) ?? throw new InvalidOperationException("User not found");

            // Ensure equipment ids are valid
            var equipmentIds = validItems.Select(i => i.EquipmentId).Distinct().ToList();
            var equipments = await _db.Equipments.Where(e => equipmentIds.Contains(e.Id)).ToListAsync();
            if (equipments.Count != equipmentIds.Count)
            {
                ModelState.AddModelError("", "One or more selected equipment items are invalid.");
                model.AvailableEquipments = await _db.Equipments.AsNoTracking().OrderBy(e => e.Name).ToListAsync();
                return View(model);
            }

            var request = new RentalRequest
            {
                StartDate = model.StartDate,
                EndDate = model.EndDate,
                Comment = model.Comment,
                Status = RentalRequestStatus.Pending,
                UserId = user.Id,
            };

            foreach (var itm in validItems)
            {
                request.Items.Add(new RentalRequestItem
                {
                    EquipmentId = itm.EquipmentId,
                    Quantity = itm.Quantity
                });
            }

            _db.RentalRequests.Add(request);
            await _db.SaveChangesAsync();

            _logger.LogInformation("User {UserId} created rental request {RequestId}", user.Id, request.Id);

            return RedirectToAction(nameof(Index));
        }

        // POST: /RentalRequests/Approve/5
        // Admin only
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var request = await _db.RentalRequests
                .Include(r => r.Items)
                .ThenInclude(i => i.Equipment)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (request == null) return NotFound();

            if (request.Status != RentalRequestStatus.Pending)
            {
                ModelState.AddModelError("", "Only pending requests can be approved.");
                return RedirectToAction(nameof(Details), new { id });
            }

            // Check availability
            var insufficient = request.Items
                .Where(i => i.Equipment!.AvailableQuantity < i.Quantity)
                .Select(i => new { i.Equipment!.Name, i.Equipment!.AvailableQuantity, i.Quantity })
                .ToList();

            if (insufficient.Any())
            {
                // Provide a readable message
                var msg = string.Join("; ", insufficient.Select(x => $"{x.Name}: available {x.AvailableQuantity}, requested {x.Quantity}"));
                TempData["Error"] = "Cannot approve — insufficient availability: " + msg;
                return RedirectToAction(nameof(Details), new { id });
            }

            // Deduct quantities
            foreach (var item in request.Items)
            {
                var eq = item.Equipment!;
                eq.AvailableQuantity -= item.Quantity;
                _db.Equipments.Update(eq);
            }

            request.Status = RentalRequestStatus.Approved;
            _db.RentalRequests.Update(request);

            await _db.SaveChangesAsync();

            _logger.LogInformation("Admin {Admin} approved rental request {RequestId}", User.Identity?.Name, request.Id);

            return RedirectToAction(nameof(Details), new { id });
        }

        // POST: /RentalRequests/Reject/5
        // Admin only
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id, string? reason = null)
        {
            var request = await _db.RentalRequests.FindAsync(id);
            if (request == null) return NotFound();

            if (request.Status != RentalRequestStatus.Pending)
            {
                TempData["Error"] = "Only pending requests can be rejected.";
                return RedirectToAction(nameof(Details), new { id });
            }

            request.Status = RentalRequestStatus.Rejected;
            _db.RentalRequests.Update(request);
            await _db.SaveChangesAsync();

            _logger.LogInformation("Admin {Admin} rejected rental request {RequestId}", User.Identity?.Name, id);

            return RedirectToAction(nameof(Details), new { id });
        }

        // POST: /RentalRequests/Cancel/5
        // Owner or Admin can cancel. If already approved, restore equipment quantities.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var request = await _db.RentalRequests
                .Include(r => r.Items).ThenInclude(i => i.Equipment)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (request == null) return NotFound();

            var currentUser = await _userManager.GetUserAsync(User);
            var isOwner = request.UserId == currentUser?.Id;
            if (!isOwner && !User.IsInRole("Admin"))
                return Forbid();

            if (request.Status == RentalRequestStatus.Cancelled)
            {
                TempData["Error"] = "Request is already cancelled.";
                return RedirectToAction(nameof(Details), new { id });
            }

            // If approved, restore quantities
            if (request.Status == RentalRequestStatus.Approved)
            {
                foreach (var item in request.Items)
                {
                    var eq = item.Equipment!;
                    eq.AvailableQuantity += item.Quantity;
                    _db.Equipments.Update(eq);
                }
            }

            request.Status = RentalRequestStatus.Cancelled;
            _db.RentalRequests.Update(request);
            await _db.SaveChangesAsync();

            _logger.LogInformation("User {User} cancelled rental request {RequestId}", currentUser?.Id ?? "unknown", id);

            return RedirectToAction(nameof(Index));
        }
    }

    // View models used by the controller
    public class CreateRentalRequestViewModel
    {
        [Required]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [StringLength(1000)]
        public string? Comment { get; set; }

        // Items posted from the form. Bind as Items[0].EquipmentId, Items[0].Quantity, etc.
        public List<EquipmentItemModel> Items { get; set; } = new();

        // Populated for the GET to show available equipments
        public List<Equipment> AvailableEquipments { get; set; } = new();
    }

    public class EquipmentItemModel
    {
        [Required]
        public int EquipmentId { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}