using BankZywnosci.DTOs;
using BankZywnosci.Models;

namespace BankZywnosci.Services.Interfaces;

public interface IRuchMagazynowyService
{
    Task ZarejestrujPrzyjecieAsync(Produkt produkt, int iloscPrzyjeta, string operatorNazwa);
    Task ZarejestrujWydaniaAsync(Zapotrzebowanie zapotrzebowanie, IEnumerable<PozycjaDoboruDto> wydanePozycje, string operatorNazwa);
}

