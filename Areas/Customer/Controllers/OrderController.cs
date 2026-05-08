using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Data;
using OnlineShop.Models;
using OnlineShop.Utility;
using System.Threading.Tasks;

namespace OnlineShop.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrderController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Checkout()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Checkout(Order order)
        {
            List<Product> products = HttpContext.Session.Get<List<Product>>("products");
            if(products != null)
            {
                foreach(var product in products)
                {
                    OrderDetail orderDetail = new OrderDetail();
                    orderDetail.ProductId = product.Id;
                    order.OrderDetails.Add(orderDetail);
                }
            }
            order.OrderNumber=GetOrderNo();
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            HttpContext.Session.Set("products", new List<Product>());
            TempData["save"] = "Your order has been completed successfully.";
            return RedirectToAction("Index","Home");
        }
        
        public string GetOrderNo()
        {
            int rowCount = _context.Orders.ToList().Count()+1;
            return rowCount.ToString("00");
        }
    }
}
