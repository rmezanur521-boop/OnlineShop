using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Data;
using OnlineShop.Models;
using System.Threading.Tasks;
using UserApp.ViewModels;

namespace OnlineShop.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class UserController : Controller
    {
        UserManager<IdentityUser> _userManager;
        private readonly ApplicationDbContext _context;

        public UserController(UserManager<IdentityUser> manager, ApplicationDbContext context)
        {
            _userManager = manager;
            _context = context;
        }
        public IActionResult Index()
        {
            return View(_context.ApplicationUsers.ToList());
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    EmailConfirmed = true // 🔥 important
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "User");
                    
                    TempData["save"] = "User created successfully";
                    return RedirectToAction("Index");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }

            return View(model);
        }
        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            if (userId == null || token == null)
                return View("Error");

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return View("Error");

            var result = await _userManager.ConfirmEmailAsync(user, token);

            if (result.Succeeded)
                return View("ConfirmEmail");

            return View("Error");
        }
        public async Task<IActionResult> Edit(string id)
        {
            if(id == null)
            {
                NotFound();
            }
            var user =await _context.ApplicationUsers.FirstOrDefaultAsync(x => x.Id == id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }
        [HttpPost]
        public async Task<IActionResult> EditAsync(string? id, ApplicationUser user)
        {
            var exsitUser = await _context.ApplicationUsers.FirstOrDefaultAsync(x => x.Id == user.Id);
            if (exsitUser == null)
            {
                return NotFound();
            }
            if (user != null)
            {
                exsitUser.FirstName = user.FirstName;
                exsitUser.LastName = user.LastName;
                //_context.ApplicationUsers.Update(user);
                await _context.SaveChangesAsync();
                TempData["edit"] = "User edited succesfuly";
                return RedirectToAction("Index");
            }
            return View(exsitUser);
        }
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                NotFound();
            }
            var user = await _context.ApplicationUsers.FirstOrDefaultAsync(x => x.Id == id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }
        public async Task<IActionResult> Lockout(string id)
        {
            if (id == null)
            {
                NotFound();
            }
            var user = await _context.ApplicationUsers.FirstOrDefaultAsync(x => x.Id == id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }
        [HttpPost,ActionName("Lockout")]
        public async Task<IActionResult> LockoutConfirm(string id)
        {
            if (id == null)
            {
                NotFound();
            }
            var user = await _context.ApplicationUsers.FirstOrDefaultAsync(x => x.Id == id);
            if (user == null)
            {
                return NotFound();
            }
           user.LockoutEnd=DateTime.Now.AddYears(100);
            var rowAffcted=_context.SaveChanges();
            if (rowAffcted > 0)
            {

                TempData["delete"] = "User Lockout Succesfuly";
                return RedirectToAction("Index");

            }
            return View(user);
        }
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                NotFound();
            }
            var user = await _context.ApplicationUsers.FirstOrDefaultAsync(x => x.Id == id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            if (id == null)
            {
                NotFound();
            }
            var user = await _context.ApplicationUsers.FirstOrDefaultAsync(x => x.Id == id);
            if (user == null)
            {
                return NotFound();
            }
            _context.ApplicationUsers.Remove(user);
            var rowAffcted = _context.SaveChanges();
            if (rowAffcted > 0)
            {

                TempData["delete"] = "User deleted Succesfuly";
                return RedirectToAction("Index");

            }
            return View(user);
        }
        public async Task<IActionResult> Active(string id)
        {
            if (id == null)
            {
                NotFound();
            }
            var user = await _context.ApplicationUsers.FirstOrDefaultAsync(x => x.Id == id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }
        [HttpPost, ActionName("Active")]
        public async Task<IActionResult> ActiveConfirm(string id)
        {
            if (id == null)
            {
                NotFound();
            }
            var user = await _context.ApplicationUsers.FirstOrDefaultAsync(x => x.Id == id);
            if (user == null)
            {
                return NotFound();
            }
            user.LockoutEnd = DateTime.Now.AddDays(-1);
            var rowAffcted = _context.SaveChanges();
            if (rowAffcted > 0)
            {

                TempData["edit"] = "User has been Active Succesfuly";
                return RedirectToAction("Index");

            }
            return View(user);
        }

    }
}
