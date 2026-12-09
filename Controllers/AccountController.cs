using CatalogSupermarket.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CatalogSupermarket.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public AccountController(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToPage("/Index");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Json(new { success = false, message = "Utilizator negăsit." });

            // 1. Actualizare Nume
            user.NumeComplet = model.Nume;
            var updateResult = await _userManager.UpdateAsync(user);

            if (!updateResult.Succeeded)
                return Json(new { success = false, message = "Eroare la actualizarea numelui." });

            // 2. Actualizare Parolă (doar dacă sunt completate ambele câmpuri)
            if (!string.IsNullOrEmpty(model.ParolaCurenta) && !string.IsNullOrEmpty(model.ParolaNoua))
            {
                var passwordResult = await _userManager.ChangePasswordAsync(user, model.ParolaCurenta, model.ParolaNoua);
                if (!passwordResult.Succeeded)
                {
                    var error = passwordResult.Errors.FirstOrDefault()?.Description ?? "Parola curentă incorectă sau parola nouă nu respectă regulile.";
                    return Json(new { success = false, message = error });
                }
            }

            return Json(new { success = true });
        }
    }

    // Model pentru primirea datelor JSON
    public class UpdateProfileRequest
    {
        public string Nume { get; set; } = string.Empty;
        public string? ParolaCurenta { get; set; }
        public string? ParolaNoua { get; set; }
    }
}