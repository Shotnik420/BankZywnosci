using BankZywnosci.Data;
using BankZywnosci.Models;
using BankZywnosci.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;

namespace BankZywnosci.Repositories;

public class ZapotrzebowanieRepository(BankDbContext db) : IZapotrzebowanieRepository
{
    public Task<List<Zapotrzebowanie>> PobierzWszystkieAsync() =>
        db.Zapotrzebowania
            .OrderByDescending(z => z.DataUtworzenia)
            .ToListAsync();

    public Task<List<Zapotrzebowanie>> PobierzDlaOrganizacjiAsync(string nazwaOrganizacji) =>
        db.Zapotrzebowania
            .Where(z => z.Odbiorca == nazwaOrganizacji)
            .OrderByDescending(z => z.DataUtworzenia)
            .ToListAsync();

    public Task<List<Zapotrzebowanie>> PobierzDlaMagazynieraAsync(string magazynierLogin) =>
        db.Zapotrzebowania
            .Where(z => z.PrzypisanyMagazynier == magazynierLogin)
            .OrderByDescending(z => z.DataUtworzenia)
            .ToListAsync();

    public Task<Zapotrzebowanie?> PobierzPoIdAsync(ObjectId id) =>
        db.Zapotrzebowania.FirstOrDefaultAsync(z => z.Id == id);

    public async Task DodajAsync(Zapotrzebowanie zapotrzebowanie)
    {
        db.Zapotrzebowania.Add(zapotrzebowanie);
        await db.SaveChangesAsync();
    }

    public Task ZapiszZmianyAsync() =>
        db.SaveChangesAsync();
}
