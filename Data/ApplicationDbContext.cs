using Microsoft.EntityFrameworkCore;
using CatalogSupermarket.Models;

namespace CatalogSupermarket.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Categorie> Categorii { get; set; }
        public DbSet<Produs> Produse { get; set; }
        public DbSet<Producator> Producatori { get; set; }
        public DbSet<Comanda> Comenzi { get; set; }
        public DbSet<DetaliiComanda> DetaliiComenzi { get; set; }
        public DbSet<Recenzie> Recenzii { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Produs>()
                .Property(p => p.Pret)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Comanda>()
                .Property(c => c.Total)
                .HasColumnType("decimal(18,2)");
        }
    }
}