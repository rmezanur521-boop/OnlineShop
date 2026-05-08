using Microsoft.AspNetCore.Mvc;
using OnlineShop.Data;
using OnlineShop.Models;
namespace OnlineShop.Areas.Admin.Controllers
{
     [Area("Admin")]
    
    public class ProductTypeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductTypeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(_context.ProductTypes.ToList());
        }
        public IActionResult AddProductType()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddProductType(ProductType productType )
        {
            var product = _context.ProductTypes.Add(productType);
            await _context.SaveChangesAsync();
            TempData["save"] = "Product type has been added";
            return RedirectToAction("Index");
        }
        public IActionResult UpdateType(int id)
        {
            if(id == null)
            {
                return BadRequest("Type is not found");
            }
            var type = _context.ProductTypes.Find(id);
            return View(type);  
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateType( ProductType model)
        {
            if (model == null)
                return NotFound();

            var existing = await _context.ProductTypes.FindAsync(model.Id);
            if (existing == null)
                return NotFound();

            existing.ProductName = model.ProductName;

            _context.ProductTypes.Update(existing);
            await _context.SaveChangesAsync();

            TempData["edit"] = "Product type has been Updated";
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> DetailsType(int id)
        {
            var type =await _context.ProductTypes.FindAsync(id);
            return View(type);
        }
        public async Task<IActionResult> DeleteType(int id)
        {
            var type =await _context.ProductTypes.FindAsync(id);
            return View(type);
        }
        [HttpPost,ActionName("DeleteType")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteTypeConfirmation(int id )
        {
            if (id == null)
                return NotFound();

            var type = await _context.ProductTypes.FindAsync(id);
            if (type != null)
            {
            _context.ProductTypes.Remove(type);
            await _context.SaveChangesAsync();
                TempData["delete"] = "Product type deleted";
            }
            return RedirectToAction(nameof(Index));
            
        }

    }
}
