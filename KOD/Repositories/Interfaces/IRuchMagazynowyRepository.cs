using BankZywnosci.Models;

namespace BankZywnosci.Repositories.Interfaces;

public interface IRuchMagazynowyRepository
{
    Task<List<RuchMagazynowy>> PobierzDoRaportuAsync(
        DateTime dataOdUtc,
        DateTime dataDoExclusiveUtc,
        string? kategoria,
        string? typOperacji);

    Task DodajAsync(RuchMagazynowy ruch);
    Task DodajWieleAsync(IEnumerable<RuchMagazynowy> ruchy);
}

