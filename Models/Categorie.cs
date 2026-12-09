namespace CatalogSupermarket.Models
{
    public class Categorie
    {
        public int Id { get; set; }
        public string Nume { get; set; } = string.Empty;
        public string Descriere { get; set; } = string.Empty;
        public ICollection<Produs> Produse { get; set; } = new List<Produs>();
    }
}