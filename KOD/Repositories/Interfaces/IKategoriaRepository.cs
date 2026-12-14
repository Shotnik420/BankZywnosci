using BankZywnosci.Models;

namespace BankZywnosci.Repositories.Interfaces;

public interface IKategoriaRepository
{
    Task<List<Kategoria>> PobierzWszystkieAsync();
    Task<Kategoria?> PobierzPoNazwieAsync(string nazwa);
}
