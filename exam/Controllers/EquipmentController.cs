using System.Threading.Tasks;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Authorization;
using exam.Data;
using exam.Models;

namespace exam.Controllers
{
    public class EquipmentController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly ILogger<EquipmentController> _logger;

        public EquipmentController(ApplicationDbContext db, ILogger<EquipmentController> logger)
        {
            _db = db;
            _logger = logger;
        }

        // GET: /Equipment
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var equipments = await _db.Equipments
                                      .AsNoTracking()
                                      .OrderBy(e => e.Name)
                                      .ToListAsync();
            return View(equipments);
        }

        // GET: /Equipment/Details/5
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return BadRequest();

            var equipment = await _db.Equipments
                                     .AsNoTracking()
                                     .FirstOrDefaultAsync(e => e.Id == id.Value);

            if (equipment == null) return NotFound();

            return View(equipment);
        }

        // GET: /Equipment/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Equipment/Create
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,ShortDescription,AvailableQuantity,ImageUrl,Condition")] Equipment equipment)
        {
            if (!ModelState.IsValid)
                return View(equipment);

            _db.Equipments.Add(equipment);
            await _db.SaveChangesAsync();

            _logger.LogInformation("Equipment created: {EquipmentName} (Id: {Id})", equipment.Name, equipment.Id);

            return RedirectToAction(nameof(Index));
        }

        // GET: /Equipment/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return BadRequest();

            var equipment = await _db.Equipments.FindAsync(id.Value);
            if (equipment == null) return NotFound();

            return View(equipment);
        }

        // POST: /Equipment/Edit/5
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,ShortDescription,AvailableQuantity,ImageUrl,Condition")] Equipment equipment)
        {
            if (id != equipment.Id) return BadRequest();

            if (!ModelState.IsValid)
                return View(equipment);

            try
            {
                _db.Update(equipment);
                await _db.SaveChangesAsync();

                _logger.LogInformation("Equipment updated: {EquipmentName} (Id: {Id})", equipment.Name, equipment.Id);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EquipmentExists(equipment.Id))
                    return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: /Equipment/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return BadRequest();

            var equipment = await _db.Equipments
                                     .AsNoTracking()
                                     .FirstOrDefaultAsync(e => e.Id == id.Value);

            if (equipment == null) return NotFound();

            return View(equipment);
        }

        // POST: /Equipment/Delete/5
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var equipment = await _db.Equipments.FindAsync(id);
            if (equipment == null) return NotFound();

            // Prevent deleting equipment that is referenced by request items
            var inUse = await _db.RentalRequestItems.AnyAsync(i => i.EquipmentId == id);
            if (inUse)
            {
                TempData["Error"] = "Cannot delete equipment that is referenced by rental requests.";
                return RedirectToAction(nameof(Delete), new { id });
            }

            _db.Equipments.Remove(equipment);
            await _db.SaveChangesAsync();

            _logger.LogInformation("Equipment deleted: {EquipmentName} (Id: {Id})", equipment.Name, id);

            return RedirectToAction(nameof(Index));
        }

        private bool EquipmentExists(int id) =>
            _db.Equipments.Any(e => e.Id == id);
    }
}
