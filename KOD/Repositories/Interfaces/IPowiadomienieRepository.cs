using BankZywnosci.DTOs;
using BankZywnosci.Models;
using MongoDB.Bson;

namespace BankZywnosci.Repositories.Interfaces;

public interface IPowiadomienieRepository
{
    Task<List<Powiadomienie>> PobierzDlaOrganizacjiAsync(string nazwaOrganizacji);
    Task<Powiadomienie?> PobierzPoIdAsync(ObjectId id);
    Task DodajAsync(Powiadomienie powiadomienie);
    Task ZapiszZmianyAsync();
    Task UsunAsync(Powiadomienie powiadomienie);
}
