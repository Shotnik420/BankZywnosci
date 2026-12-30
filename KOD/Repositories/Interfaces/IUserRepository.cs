using BankZywnosci.Models;

namespace BankZywnosci.Repositories.Interfaces;

public interface IUserRepository
{
    Task<User?> PobierzPoLoginieAsync(string login);
    Task<User?> PobierzPoEmailuAsync(string email);
    Task<List<User>> PobierzPoRoliAsync(string rola);
    Task<List<User>> PobierzWszystkichAsync();
    Task DodajAsync(User user);
    Task UsunAsync(User user);
    Task ZapiszZmianyAsync();
}
