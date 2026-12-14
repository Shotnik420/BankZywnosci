using BankZywnosci.Models;
using MongoDB.Bson;

namespace BankZywnosci.Repositories.Interfaces;

public interface IZapotrzebowanieRepository
{
    Task<List<Zapotrzebowanie>> PobierzWszystkieAsync();
    Task<List<Zapotrzebowanie>> PobierzDlaOrganizacjiAsync(string nazwaOrganizacji);
    Task<List<Zapotrzebowanie>> PobierzDlaMagazynieraAsync(string magazynierLogin);
    Task<Zapotrzebowanie?> PobierzPoIdAsync(ObjectId id);
    Task DodajAsync(Zapotrzebowanie zapotrzebowanie);
    Task ZapiszZmianyAsync();
}
