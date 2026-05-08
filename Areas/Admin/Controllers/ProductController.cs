using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Data;
using OnlineShop.Models;
using System.Threading.Tasks;

namespace OnlineShop.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ProductController(IWebHostEnvironment env, ApplicationDbContext context)
        {
            _env = env;
            _context = context;
        }

        public IActionResult Index()
        {
            var bind = _context.Products.Include(s=>s.SpecialTag)
                .Include(t=>t.ProductType).ToList();
            return View(bind);
        }
        [HttpPost]

        public IActionResult Index(decimal? lowAmount, decimal? largeAmount)
        {
            ViewBag.low = lowAmount;
            ViewBag.large = largeAmount;

            var productsQuery = _context.Products
                .Include(s => s.SpecialTag)
                .Include(t => t.ProductType)
                .AsQueryable();

            if (lowAmount != null && largeAmount != null)
            {
                productsQuery = productsQuery.Where(p => p.Price >= lowAmount && p.Price <= largeAmount);
            }

            var products = productsQuery.ToList();

            return View(products);
        }
        public IActionResult Create()
        {
            PopulateDropdowns();
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product, IFormFile image)
        {
            //if (!ModelState.IsValid)
            //{
                var searchProduct = await _context.Products.FirstOrDefaultAsync(p => p.Name == product.Name);
                if (searchProduct != null)
                {
                    PopulateDropdowns();
                    ViewBag.message = "This product is already exist.";
                    return View(product);
                }
                if(image!=null)
                {
                    var name = Path.Combine(_env.WebRootPath+"/Images"
                        ,Path.GetFileName(image.FileName));
                    await image.CopyToAsync(new FileStream(name, FileMode.Create));
                    product.Image = "Images/" + image.FileName;
                }
                else
                {
                    product.Image = "Images/blank.jpg";
                }
                _context.Products.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            //}
            //return View(product);
        }
        public IActionResult Edit(int? id)
        {
            PopulateDropdowns();
            if (id == null)
            {
                return NotFound();
            }
            var product = _context.Products.Include(s => s.SpecialTag)
                .Include(t => t.ProductType)
                .FirstOrDefault(t => t.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Product product, IFormFile image)
        {
            //if (!ModelState.IsValid)
            //{
                if (image != null)
                {
                    var name = Path.Combine(_env.WebRootPath + "/Images"
                        , Path.GetFileName(image.FileName));
                    await image.CopyToAsync(new FileStream(name, FileMode.Create));
                    product.Image = "Images/" + image.FileName;
                }
                else
                {
                    product.Image = "Images/blank.jpg";
                }
                _context.Products.Update(product);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
        //    return View(product);
        //}

        public IActionResult Details(int id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var product = _context.Products.Include(s => s.SpecialTag)
                .Include(t => t.ProductType)
                .FirstOrDefault(t => t.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
        public IActionResult Delete(int id)
        {
            var product = _context.Products.Include(s => s.SpecialTag)
                .Include(t => t.ProductType)
                .FirstOrDefault(t => t.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
        [HttpPost,ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = _context.Products.Include(s => s.SpecialTag)
                .Include(t => t.ProductType)
                .FirstOrDefault(t => t.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            else
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
        }


        // ================== Private Helper Methods ==================

        private void PopulateDropdowns()
        {

            ViewBag.ProductTypes = new SelectList(_context.ProductTypes.OrderBy(t => t.ProductName), "Id", "ProductName");

            ViewBag.SpecialTags = new SelectList(
                _context.SpecialTags.OrderBy(t => t.Name),
                "Id", "Name");
        }
    }
}
