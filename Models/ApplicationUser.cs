using Microsoft.AspNetCore.Identity;

namespace CatalogSupermarket.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string NumeComplet { get; set; } = string.Empty;
        public int PuncteFidelitate { get; set; }
        public string? ImagineProfilUrl { get; set; }
    }
}