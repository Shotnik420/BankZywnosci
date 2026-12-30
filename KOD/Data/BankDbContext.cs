using BankZywnosci.Models;
using Microsoft.EntityFrameworkCore;
using MongoDB.EntityFrameworkCore.Extensions;

namespace BankZywnosci.Data;

public class BankDbContext : DbContext
{
    public BankDbContext(DbContextOptions<BankDbContext> options) : base(options)
    {
        Database.AutoTransactionBehavior = AutoTransactionBehavior.Never;
    }

    public DbSet<Kategoria> Kategorie => Set<Kategoria>();
    public DbSet<Produkt> Produkty => Set<Produkt>();
    public DbSet<Zapotrzebowanie> Zapotrzebowania => Set<Zapotrzebowanie>();
    public DbSet<User> Uzytkownicy => Set<User>();
    public DbSet<Powiadomienie> Powiadomienia => Set<Powiadomienie>();
    public DbSet<RuchMagazynowy> RuchyMagazynowe => Set<RuchMagazynowy>();
    public DbSet<PasswordResetToken> TokenyResetuHasla => Set<PasswordResetToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Kategoria>().ToCollection("kategorie");
        modelBuilder.Entity<Produkt>().ToCollection("produkty");
        modelBuilder.Entity<Zapotrzebowanie>(entity =>
        {
            entity.ToCollection("zapotrzebowania");
            entity.OwnsMany(z => z.DobraneProdukty);
        });
        modelBuilder.Entity<User>().ToCollection("usery");
        modelBuilder.Entity<Powiadomienie>().ToCollection("powiadomienia");
        modelBuilder.Entity<RuchMagazynowy>().ToCollection("ruchy_magazynowe");
        modelBuilder.Entity<PasswordResetToken>().ToCollection("tokeny_resetu_hasla");
    }
}
