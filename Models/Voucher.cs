using System.ComponentModel.DataAnnotations;

namespace CatalogSupermarket.Models
{
    public class Voucher
    {
        public int Id { get; set; }

        [Required]
        public string NumeUtilizator { get; set; } = string.Empty;

        [Required]
        public string TipReducere { get; set; } = string.Empty;

        public int ProcentReducere { get; set; } = 30;

        public bool EsteFolosit { get; set; } = false;

        public DateTime DataAchizitie { get; set; } = DateTime.Now;
    }
}