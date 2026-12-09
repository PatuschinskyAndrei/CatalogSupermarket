using System;
using System.ComponentModel.DataAnnotations;

namespace CatalogSupermarket.Models
{
    public class Comanda
    {
        public int Id { get; set; }

        // Adaugă semnul întrebării (?) pentru a permite null la inițializare
        public string? NumeUtilizator { get; set; }

        public decimal Total { get; set; }
        public DateTime DataComanda { get; set; }
        public string? Status { get; set; }
        public int PuncteAcumulate { get; set; }
        public int? VoucherFolositId { get; set; }
    }
}