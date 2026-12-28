using BankZywnosci.Data;
using BankZywnosci.Models;
using BankZywnosci.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BankZywnosci.Repositories;

public class RuchMagazynowyRepository(BankDbContext db) : IRuchMagazynowyRepository
{
    public Task<List<RuchMagazynowy>> PobierzDoRaportuAsync(
        DateTime dataOdUtc,
        DateTime dataDoExclusiveUtc,
        string? kategoria,
        string? typOperacji)
    {
        IQueryable<RuchMagazynowy> query = db.RuchyMagazynowe
            .Where(r => r.DataOperacji >= dataOdUtc && r.DataOperacji < dataDoExclusiveUtc);

        if (!string.IsNullOrWhiteSpace(kategoria))
        {
            var kat = kategoria.Trim();
            query = query.Where(r => r.Kategoria == kat);
        }

        if (!string.IsNullOrWhiteSpace(typOperacji))
        {
            var typ = typOperacji.Trim();
            query = query.Where(r => r.TypOperacji == typ);
        }

        return query
            .OrderBy(r => r.DataOperacji)
            .ToListAsync();
    }

    public async Task DodajAsync(RuchMagazynowy ruch)
    {
        db.RuchyMagazynowe.Add(ruch);
        await db.SaveChangesAsync();
    }

    public async Task DodajWieleAsync(IEnumerable<RuchMagazynowy> ruchy)
    {
        var lista = ruchy.ToList();
        if (lista.Count == 0) return;

        db.RuchyMagazynowe.AddRange(lista);
        await db.SaveChangesAsync();
    }
}

