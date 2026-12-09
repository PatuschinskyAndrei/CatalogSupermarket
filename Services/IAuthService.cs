using CatalogSupermarket.Models;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;

namespace CatalogSupermarket.Services
{
    /// <summary>
    /// Interfață dedicată decuplării logicii de autentificare de controler (Separation of Concerns).
    /// Permite o arhitectură modulară, testabilă și independentă de framework-ul nativ.
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// Gestionează logica de business pentru verificarea credențialelor și crearea cookie-ului de sesiune.
        /// </summary>
        /// <param name="model">Modelul de date ce încapsulează email-ul, parola și opțiunea de reținere cont.</param>
        Task<SignInResult> LoginAsync(LoginViewModel model);

        /// <summary>
        /// Gestionează procesul de înregistrare a unui utilizator nou și maparea câmpurilor extinse în baza de date.
        /// </summary>
        /// <param name="model">Modelul de date primit din formularul de înregistrare.</param>
        Task<IdentityResult> RegisterAsync(RegisterViewModel model);

        /// <summary>
        /// Distruge contextul curent de autentificare al utilizatorului la nivel de server și client.
        /// </summary>
        Task LogoutAsync();
    }
}