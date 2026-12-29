using BankZywnosci.Data;
using BankZywnosci.Models;
using BankZywnosci.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BankZywnosci.Repositories;

public class UserRepository(BankDbContext db) : IUserRepository
{
    public Task<User?> PobierzPoLoginieAsync(string login) =>
        db.Uzytkownicy.FirstOrDefaultAsync(u => u.Login == login);

    public Task<List<User>> PobierzPoRoliAsync(string rola) =>
        db.Uzytkownicy.Where(u => u.Rola == rola).ToListAsync();

    public Task<List<User>> PobierzWszystkichAsync() =>
        db.Uzytkownicy.OrderBy(u => u.Login).ToListAsync();

    public Task ZapiszZmianyAsync() =>
        db.SaveChangesAsync();
}
