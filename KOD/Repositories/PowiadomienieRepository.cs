using BankZywnosci.Data;
using BankZywnosci.Models;
using BankZywnosci.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;

namespace BankZywnosci.Repositories;

public class PowiadomienieRepository(BankDbContext db) : IPowiadomienieRepository
{
    public Task<List<Powiadomienie>> PobierzDlaOrganizacjiAsync(string nazwaOrganizacji) =>
        db.Powiadomienia
            .Where(p => p.OdbiorcaOrganizacja == nazwaOrganizacji)
            .OrderByDescending(p => p.DataUtworzenia)
            .ToListAsync();

    public Task<Powiadomienie?> PobierzPoIdAsync(ObjectId id) =>
        db.Powiadomienia.FirstOrDefaultAsync(p => p.Id == id);

    public async Task DodajAsync(Powiadomienie powiadomienie)
    {
        db.Powiadomienia.Add(powiadomienie);
        await db.SaveChangesAsync();
    }

    public async Task UsunAsync(Powiadomienie powiadomienie)
    {
        db.Powiadomienia.Remove(powiadomienie);
        await db.SaveChangesAsync();
    }

    public async Task UsunWszystkieDlaOrganizacjiAsync(string nazwaOrganizacji)
    {
        var lista = await db.Powiadomienia
            .Where(p => p.OdbiorcaOrganizacja == nazwaOrganizacji)
            .ToListAsync();

        if (lista.Count == 0) return;

        db.Powiadomienia.RemoveRange(lista);
        await db.SaveChangesAsync();
    }

    public Task ZapiszZmianyAsync() =>
        db.SaveChangesAsync();
    public async Task UsunAsync(Powiadomienie powiadomienie)
    {
        db.Powiadomienia.Remove(powiadomienie);
        await db.SaveChangesAsync();
    }
}

