namespace CatalogSupermarket.Models
{
    public class Produs
    {
        public int Id { get; set; }
        public string Nume { get; set; } = string.Empty;
        public decimal Pret { get; set; }
        public int Stoc { get; set; }

        public int? CategorieId { get; set; }
        public Categorie? Categorie { get; set; }
        public int? ProducatorId { get; set; }
        public Producator? Producator { get; set; }

        // Aceasta trebuie sa coincida cu coloana din SQL
        public string? ImagineUrl { get; set; }
    }
}