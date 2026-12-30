using BankZywnosci.Data;
using BankZywnosci.Models;
using BankZywnosci.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BankZywnosci.Repositories;

public class PasswordResetTokenRepository(BankDbContext db) : IPasswordResetTokenRepository
{
    public Task<PasswordResetToken?> PobierzAktywnyPoHashuAsync(string tokenHash) =>
        db.TokenyResetuHasla.FirstOrDefaultAsync(t => t.TokenHash == tokenHash && !t.Used);

    public Task<List<PasswordResetToken>> PobierzAktywneDlaUzytkownikaAsync(string userLogin) =>
        db.TokenyResetuHasla.Where(t => t.UserLogin == userLogin && !t.Used).ToListAsync();

    public async Task DodajAsync(PasswordResetToken token)
    {
        db.TokenyResetuHasla.Add(token);
        await db.SaveChangesAsync();
    }

    public Task ZapiszZmianyAsync() =>
        db.SaveChangesAsync();
}

