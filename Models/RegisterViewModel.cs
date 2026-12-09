using System.ComponentModel.DataAnnotations;

namespace CatalogSupermarket.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Numele complet este obligatoriu.")]
        [StringLength(100, ErrorMessage = "Numele trebuie să aibă cel puțin {2} caractere.", MinimumLength = 3)]
        public string NumeComplet { get; set; } = string.Empty;

        [Required(ErrorMessage = "Adresa de email este obligatorie.")]
        [EmailAddress(ErrorMessage = "Vă rugăm introduceți o adresă de email validă.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Parola este obligatorie.")]
        [StringLength(100, ErrorMessage = "Parola trebuie să aibă minim {2} caractere.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}