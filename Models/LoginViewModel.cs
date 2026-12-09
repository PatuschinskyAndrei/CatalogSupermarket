using System.ComponentModel.DataAnnotations;

namespace CatalogSupermarket.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Adresa de email este obligatorie.")]
        [EmailAddress(ErrorMessage = "Introduceți o adresă de email validă.")]
        public string Email { get; set; } = string.Empty; // Adăugat = string.Empty;

        [Required(ErrorMessage = "Parola este obligatorie.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty; // Adăugat = string.Empty;

        public bool RememberMe { get; set; }
    }
}