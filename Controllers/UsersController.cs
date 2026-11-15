
using BookMyNest.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookMyNest.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UsersController(
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // User List
        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.ToListAsync();

            var userDetails = new List<dynamic>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                userDetails.Add(new
                {
                    User = user,
                    Roles = string.Join(", ", roles),
                    IsDisabled = user.LockoutEnd.HasValue &&
                                 user.LockoutEnd.Value > DateTimeOffset.UtcNow
                });
            }

            return View(userDetails);
        }

        // Create User - GET
        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateUserViewModel());
        }

        // Create User - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateUserViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (model.Role != "Admin" && model.Role != "Staff")
            {
                ModelState.AddModelError("Role", "Invalid role selected.");
                return View(model);
            }

            if (!await _roleManager.RoleExistsAsync(model.Role))
            {
                await _roleManager.CreateAsync(new IdentityRole(model.Role));
            }

            var user = new IdentityUser
            {
                UserName = model.Email,
                Email = model.Email,
                EmailConfirmed = true,
                LockoutEnabled = true
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, model.Role);

                TempData["Success"] = "User created successfully!";
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(model);
        }

        // Enable / Disable User
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                TempData["Error"] = "Admin accounts cannot be disabled here.";
                return RedirectToAction(nameof(Index));
            }

            await _userManager.SetLockoutEnabledAsync(user, true);

            bool isDisabled = user.LockoutEnd.HasValue &&
                              user.LockoutEnd.Value > DateTimeOffset.UtcNow;

            if (isDisabled)
            {
                await _userManager.SetLockoutEndDateAsync(user, null);
                TempData["Success"] = "User enabled successfully!";
            }
            else
            {
                await _userManager.SetLockoutEndDateAsync(
                    user, DateTimeOffset.UtcNow.AddYears(100));

                TempData["Success"] = "User disabled successfully!";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
