using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Areas.Admin.Models;
using OnlineShop.Data;
using System.Security.AccessControl;
using System.Threading.Tasks;

namespace OnlineShop.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class RoleController : Controller
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public RoleController(RoleManager<IdentityRole> roleManager, ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _roleManager = roleManager;
            _context = context;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            var roles = _roleManager.Roles.ToList();
            ViewBag.Roles = roles;
            return View(roles);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string name)
        {
            IdentityRole role=new IdentityRole();
            role.Name = name;
            var isExsit =await _roleManager.RoleExistsAsync(role.Name.Trim());
            if (isExsit)
            {
                ViewBag.message = "This role is already exist";
                ViewBag.name= name;
            }
            var result =await _roleManager.CreateAsync(role);
            if (result.Succeeded)
            {
                TempData["save"] = "Role created succesfully";
                return RedirectToAction("Index");

            }
            return View();
        }
        public async Task<IActionResult> Edit( string id)
        {
            var role=await _roleManager.FindByIdAsync(id);
            if (role == null)
            {
                return NotFound();
            }
            ViewBag.Id = role.Id;
            ViewBag.Name = role.Name;
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, string name)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null)
            {
                return NotFound();
            }
            role.Name = name;
            var isExsit =await _roleManager.RoleExistsAsync(name);
            if (isExsit)
            {
                ViewBag.message = "This role is already exist";
                ViewBag.name= name;
                return View();
            }
            var result =await _roleManager.UpdateAsync(role);
            if (result.Succeeded)
            {
                TempData["save"] = "Role has been Updte succesfully";
                return RedirectToAction("Index");

            }
            return View();
        }
        public async Task<IActionResult> Delete( string id)
        {
            var role=await _roleManager.FindByIdAsync(id);
            if (role == null)
            {
                return NotFound();
            }
            ViewBag.Id = role.Id;
            ViewBag.Name = role.Name;
            return View();
        }
        [HttpPost,ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirm(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null)
            {
                return NotFound();
            }
            var result =await _roleManager.DeleteAsync(role);
            if (result.Succeeded)
            {
                TempData["delete"] = "Role has been deleted succesfully";
                return RedirectToAction("Index");

            }
            return View();
        }
        //Role assign
        public IActionResult Assign()
        {
            ViewBag.UserId = new SelectList(_context.ApplicationUsers
                .Where(l=>l.LockoutEnd<DateTime.Now|| l.LockoutEnd==null)
                .ToList(), "Id", "UserName");
            ViewBag.RoleId = new SelectList(_roleManager.Roles.ToList(), "Name", "Name");
           return View();
        }
        [HttpPost]
        public async Task<IActionResult> Assign(RoleUserViewModel model)
        {
            var user = await _context.ApplicationUsers.FirstOrDefaultAsync(c => c.Id == model.UserId);
            var isExsit = await _userManager.IsInRoleAsync(user, model.RoleId);
            if (isExsit)
            {
                ViewBag.message = "This role is already exist";
                ViewBag.UserId = new SelectList(_context.ApplicationUsers
                .Where(l => l.LockoutEnd < DateTime.Now || l.LockoutEnd == null)
                .ToList(), "Id", "UserName");
                ViewBag.RoleId = new SelectList(_roleManager.Roles.ToList(), "Name", "Name");
                return View();
            }
            var role = await _userManager.AddToRoleAsync(user, model.RoleId);
            if (role.Succeeded)
            {
                TempData["save"] = "Role has been assign succesfully";
                return RedirectToAction("Index");

            }
            return View();

        }
        public ActionResult AssignUserRole()
        {
            var result = from ur in _context.UserRoles
                         join r in _context.Roles on ur.RoleId equals r.Id
                         join a in _context.ApplicationUsers on ur.UserId equals a.Id
                         select new UserRoleMaping()
                         {
                             UserId = ur.UserId,
                             RoleId = ur.RoleId,
                             UserName=a.UserName,
                             RoleName = r.Name
                         };
            ViewBag.UserRole= result;
            return View(result);
        }
    }
}