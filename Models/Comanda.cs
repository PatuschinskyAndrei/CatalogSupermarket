namespace CatalogSupermarket.Models
{
    public class Comanda
    {
        public int Id { get; set; }
        public DateTime DataComanda { get; set; }
        public decimal Total { get; set; }
        public ICollection<DetaliiComanda> DetaliiComenzi { get; set; } = new List<DetaliiComanda>();
    }
}