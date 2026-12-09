using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using CatalogSupermarket.Models;

namespace CatalogSupermarket.Data
{
    // Modificat: Folosim ApplicationUser în loc de IdentityUser
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Categorie> Categorii { get; set; } = default!;
        public DbSet<Produs> Produse { get; set; } = default!;
        public DbSet<Producator> Producatori { get; set; } = default!;
        public DbSet<Comanda> Comenzi { get; set; }
        public DbSet<DetaliiComanda> DetaliiComenzi { get; set; } = default!;
        public DbSet<Recenzie> Recenzii { get; set; }
        public DbSet<Voucher> Vouchere { get; set; }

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