using BankZywnosci.Data;
using BankZywnosci.Models;
using BankZywnosci.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;

namespace BankZywnosci.Repositories;

public class ProduktRepository(BankDbContext db) : IProduktRepository
{
    public Task<List<Produkt>> PobierzWszystkieAsync() =>
        db.Produkty.ToListAsync();

    public Task<List<Produkt>> PobierzPoKategoriiAsync(string kategoria) =>
        db.Produkty
            .Where(p => p.Kategoria == kategoria && p.IloscNaStanie > 0)
            .ToListAsync();

    public Task<Produkt?> PobierzPoIdAsync(ObjectId id) =>
        db.Produkty.FirstOrDefaultAsync(p => p.Id == id);

    public async Task DodajAsync(Produkt produkt)
    {
        db.Produkty.Add(produkt);
        await db.SaveChangesAsync();
    }

    public Task ZapiszZmianyAsync() =>
        db.SaveChangesAsync();
    public async Task UsunAsync(Produkt produkt)
    {
        db.Produkty.Remove(produkt);
        await db.SaveChangesAsync();
    }
}
