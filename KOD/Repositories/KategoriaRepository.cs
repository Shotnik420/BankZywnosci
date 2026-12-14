using BankZywnosci.Data;
using BankZywnosci.Models;
using BankZywnosci.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BankZywnosci.Repositories;

public class KategoriaRepository(BankDbContext db) : IKategoriaRepository
{
    public Task<List<Kategoria>> PobierzWszystkieAsync() =>
        db.Kategorie.OrderBy(k => k.Nazwa).ToListAsync();

    public Task<Kategoria?> PobierzPoNazwieAsync(string nazwa) =>
        db.Kategorie.FirstOrDefaultAsync(k => k.Nazwa == nazwa);
}
