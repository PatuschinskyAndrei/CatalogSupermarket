namespace CatalogSupermarket.Models
{
    public class Recenzie
    {
        public int Id { get; set; }
        public int ProdusId { get; set; }
        public Produs? Produs { get; set; }
        public string Comentariu { get; set; } = string.Empty;
        public int Nota { get; set; }
    }
}