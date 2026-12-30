using BankZywnosci.Models;

namespace BankZywnosci.Repositories.Interfaces;

public interface IPasswordResetTokenRepository
{
    Task<PasswordResetToken?> PobierzAktywnyPoHashuAsync(string tokenHash);
    Task<List<PasswordResetToken>> PobierzAktywneDlaUzytkownikaAsync(string userLogin);
    Task DodajAsync(PasswordResetToken token);
    Task ZapiszZmianyAsync();
}

