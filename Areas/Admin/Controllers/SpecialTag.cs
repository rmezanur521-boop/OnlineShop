using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Data;
using OnlineShop.Models;

namespace OnlineShop.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SpecialTagController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SpecialTagController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/SpecialTag
        public async Task<IActionResult> Index()
        {
            var specialTags = await _context.SpecialTags.ToListAsync();
            return View(specialTags);
        }

        // GET: Admin/SpecialTag/AddSpecialTag
        public IActionResult AddSpecialTag()
        {
            return View();
        }

        // POST: Admin/SpecialTag/AddSpecialTag
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddSpecialTag(SpecialTag specialTag)
        {
            if (ModelState.IsValid)
            {
                _context.SpecialTags.Add(specialTag);
                await _context.SaveChangesAsync();

                TempData["save"] = "Special tag has been added successfully.";
                return RedirectToAction(nameof(Index));
            }

            return View(specialTag);
        }

        // GET: Admin/SpecialTag/UpdateSpecialTag/5
        public async Task<IActionResult> UpdateSpecialTag(int? id)
        {
            if (id == null)
            {
                return BadRequest("Special Tag ID is required.");
            }

            var specialTag = await _context.SpecialTags.FindAsync(id);
            if (specialTag == null)
            {
                return NotFound();
            }

            return View(specialTag);
        }

        // POST: Admin/SpecialTag/UpdateSpecialTag
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateSpecialTag(SpecialTag model)
        {
            if (model == null || model.Id <= 0)
                return NotFound();

            var existing = await _context.SpecialTags.FindAsync(model.Id);
            if (existing == null)
                return NotFound();

            if (ModelState.IsValid)
            {
                existing.Name = model.Name;  
                _context.SpecialTags.Update(existing);
                await _context.SaveChangesAsync();

                TempData["edit"] = "Special tag has been updated successfully.";
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // GET: Admin/SpecialTag/DetailsSpecialTag/5
        public async Task<IActionResult> DetailsSpecialTag(int? id)
        {
            if (id == null)
                return NotFound();

            var specialTag = await _context.SpecialTags.FindAsync(id);
            if (specialTag == null)
                return NotFound();

            return View(specialTag);
        }

        // GET: Admin/SpecialTag/DeleteSpecialTag/5
        public async Task<IActionResult> DeleteSpecialTag(int? id)
        {
            if (id == null)
                return NotFound();

            var specialTag = await _context.SpecialTags.FindAsync(id);
            if (specialTag == null)
                return NotFound();

            return View(specialTag);
        }

        [HttpPost, ActionName("DeleteSpecialTag")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteSpecialTagConfirmed(int id)
        {
            var specialTag = await _context.SpecialTags.FindAsync(id);
            if (specialTag != null)
            {
                _context.SpecialTags.Remove(specialTag);
                await _context.SaveChangesAsync();

                TempData["delete"] = "Special tag has been deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}