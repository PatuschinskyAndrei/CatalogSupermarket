using CatalogSupermarket.Models;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;

namespace CatalogSupermarket.Services
{
    /// <summary>
    /// Implementarea robustă a stratului Service Layer pentru managementul identității.
    /// Încapsulează apelurile native către managerii ASP.NET Core Identity.
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        /// <summary>
        /// Constructorul injectează serviciile native de Identity necesare operării cu baza de date SQL.
        /// </summary>
        public AuthService(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        /// <summary>
        /// Execută operația de autentificare apelând componenta PasswordSignInAsync.
        /// </summary>
        public async Task<SignInResult> LoginAsync(LoginViewModel model)
        {
            // Transmitem proprietățile obiectului direct către nucleul Identity
            return await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);
        }

        /// <summary>
        /// Creează o entitate nouă ApplicationUser pe baza datelor validate din RegisterViewModel.
        /// </summary>
        public async Task<IdentityResult> RegisterAsync(RegisterViewModel model)
        {
            // Instanțierea modelului de date extins cu proprietatea custom NumeComplet
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                NumeComplet = model.NumeComplet,
                PuncteFidelitate = 0 // Valoare inițială implicită pentru utilizatorii noi
            };

            // Salvarea asincronă în baza de date prin intermediul managerului nativ
            return await _userManager.CreateAsync(user, model.Password);
        }

        /// <summary>
        /// Invalidează cookie-ul de autentificare generat în browser-ul utilizatorului.
        /// </summary>
        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }
    }
}