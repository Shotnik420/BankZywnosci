using BankZywnosci.Models;
using MongoDB.Bson;

namespace BankZywnosci.Repositories.Interfaces;

public interface IProduktRepository
{
    Task<List<Produkt>> PobierzWszystkieAsync();
    Task<List<Produkt>> PobierzPoKategoriiAsync(string kategoria);
    Task<Produkt?> PobierzPoIdAsync(ObjectId id);
    Task DodajAsync(Produkt produkt);
    Task UsunAsync(Produkt produkt);
    Task ZapiszZmianyAsync();
}
