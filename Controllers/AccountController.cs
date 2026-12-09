using CatalogSupermarket.Models;
using CatalogSupermarket.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace CatalogSupermarket.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AccountController(
            IAuthService authService,
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment webHostEnvironment)
        {
            _authService = authService;
            _signInManager = signInManager;
            _userManager = userManager;
            _webHostEnvironment = webHostEnvironment;
        }

        // ==========================================
        // RUTE PENTRU LOGIN ȘI REGISTER (Folosind ViewModel)
        // ==========================================

        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            // Validarea server-side a modelului de date primit
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                // Delegarea completă a logicii de autentificare către stratul Service Layer reîmprospătat
                var result = await _authService.LoginAsync(model);

                if (result.Succeeded)
                {
                    return RedirectToPage("/Index");
                }

                ModelState.AddModelError(string.Empty, "Email sau parolă incorecte.");
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "A apărut o eroare de sistem la procesarea autentificării.");
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            // Verificarea stării modelului conform atributelor DataAnnotations
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                // Apelarea serviciului extern refactorizat pentru scrierea securizată în SQL
                var result = await _authService.RegisterAsync(model);

                if (result.Succeeded)
                {
                    // Generarea unui context temporar de login pentru conectarea automată post-înregistrare
                    await _authService.LoginAsync(new LoginViewModel { Email = model.Email, Password = model.Password, RememberMe = false });
                    return RedirectToPage("/Index");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Eroare de comunicare cu serverul de bază de date.");
            }

            return View(model);
        }

        // ==========================================
        // SETĂRI PROFIL ȘI LOGOUT
        // ==========================================

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _authService.LogoutAsync();
            return RedirectToPage("/Index");
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile([FromForm] UpdateProfileRequest model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Json(new { success = false, message = "Utilizator negăsit." });

            // VALIDARE ȘI SALVARE IMAGINE PROFIL (Cerințe de securitate optimizate)
            if (model.ImagineProfil != null && model.ImagineProfil.Length > 0)
            {
                // 1. Validare Dimensiune: Maxim 2 MB
                if (model.ImagineProfil.Length > 2 * 1024 * 1024)
                {
                    return Json(new { success = false, message = "Imaginea depășește limita maximă de 2MB." });
                }

                // 2. Validare Tip de Conținut (Robustness check pe MIME-type)
                if (!model.ImagineProfil.ContentType.StartsWith("image/"))
                {
                    return Json(new { success = false, message = "Fișierul încărcat nu este o imagine validă." });
                }

                // 3. Whitelist extensii sigure
                string extensie = Path.GetExtension(model.ImagineProfil.FileName).ToLower();
                string[] extensiiAcceptate = { ".jpg", ".jpeg", ".png" };
                if (!extensiiAcceptate.Contains(extensie))
                {
                    return Json(new { success = false, message = "Format invalid! Sunt acceptate doar fișiere .jpg, .jpeg sau .png." });
                }

                try
                {
                    string folderProfil = Path.Combine(_webHostEnvironment.WebRootPath, "imagini", "profil");
                    if (!Directory.Exists(folderProfil))
                    {
                        Directory.CreateDirectory(folderProfil);
                    }

                    string numeFisierUnic = Guid.NewGuid().ToString() + extensie;
                    string caleFizicaFisier = Path.Combine(folderProfil, numeFisierUnic);

                    // Curățare imagini vechi de pe server
                    if (!string.IsNullOrEmpty(user.ImagineProfilUrl) && !user.ImagineProfilUrl.Contains("default-avatar.png"))
                    {
                        string vecheaCale = Path.Combine(_webHostEnvironment.WebRootPath, user.ImagineProfilUrl.TrimStart('/'));
                        if (System.IO.File.Exists(vecheaCale))
                        {
                            System.IO.File.Delete(vecheaCale);
                        }
                    }

                    using (var fileStream = new FileStream(caleFizicaFisier, FileMode.Create))
                    {
                        await model.ImagineProfil.CopyToAsync(fileStream);
                    }

                    user.ImagineProfilUrl = "/imagini/profil/" + numeFisierUnic;
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = "Eroare la procesarea imaginii: " + ex.Message });
                }
            }

            user.NumeComplet = model.Nume;
            var updateResult = await _userManager.UpdateAsync(user);

            if (!updateResult.Succeeded)
                return Json(new { success = false, message = "Eroare la actualizarea profilului în baza de date." });

            if (!string.IsNullOrEmpty(model.ParolaCurenta) && !string.IsNullOrEmpty(model.ParolaNoua))
            {
                var passwordResult = await _userManager.ChangePasswordAsync(user, model.ParolaCurenta, model.ParolaNoua);
                if (!passwordResult.Succeeded)
                {
                    var error = passwordResult.Errors.FirstOrDefault()?.Description ?? "Parola curentă incorectă sau modificarea a eșuat.";
                    return Json(new { success = false, message = error });
                }
            }

            // MODIFICARE CRITICĂ: Actualizăm cookie-ul de sesiune cu noile date ale profilului (Nume, ImagineUrl)
            await _signInManager.RefreshSignInAsync(user);

            return Json(new { success = true, imagineUrl = user.ImagineProfilUrl });
        }
    }

    public class UpdateProfileRequest
    {
        public string Nume { get; set; } = string.Empty;
        public string? ParolaCurenta { get; set; }
        public string? ParolaNoua { get; set; }
        public IFormFile? ImagineProfil { get; set; }
    }
}