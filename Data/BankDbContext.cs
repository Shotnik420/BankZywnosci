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

    public DbSet<Produkt> Produkty => Set<Produkt>();
    public DbSet<Zapotrzebowanie> Zapotrzebowania => Set<Zapotrzebowanie>();
    public DbSet<User> Uzytkownicy => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Produkt>().ToCollection("produkty");
        modelBuilder.Entity<Zapotrzebowanie>().ToCollection("zapotrzebowania");
        modelBuilder.Entity<User>().ToCollection("usery");
    }
}