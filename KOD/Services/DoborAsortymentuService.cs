using BankZywnosci.DTOs;
using BankZywnosci.Models;
using BankZywnosci.Repositories.Interfaces;
using BankZywnosci.Services.Interfaces;

namespace BankZywnosci.Services;

/// <summary>
/// Algorytm doboru asortymentu z magazynu na podstawie kategorii (strategia FEFO: First Expired, First Out).
/// Priorytetyzuje produkty z najkrótszą datą ważności, aby ograniczyć marnowanie żywności.
/// </summary>
public class DoborAsortymentuService(IProduktRepository produktRepository) : IDoborAsortymentuService
{
    public async Task<WynikDoboruDto> DobierzProduktyAsync(string kategoria, int zadanaIlosc)
    {
        var (wynik, _) = await WykonajDoborAsync(kategoria, zadanaIlosc, odejmijZeStanu: false);
        return wynik;
    }

    public async Task<WynikDoboruDto> ZarezerwujZeStanuAsync(string kategoria, int zadanaIlosc)
    {
        var (wynik, zmienionoStan) = await WykonajDoborAsync(kategoria, zadanaIlosc, odejmijZeStanu: true);
        if (zmienionoStan)
        {
            await produktRepository.ZapiszZmianyAsync();
        }
        return wynik;
    }

    private async Task<(WynikDoboruDto Wynik, bool ZmienionoStan)> WykonajDoborAsync(
        string kategoria,
        int zadanaIlosc,
        bool odejmijZeStanu)
    {
        var kategoriaNazwa = kategoria.Trim();
        var dostepne = await produktRepository.PobierzPoKategoriiAsync(kategoriaNazwa);
        var dzis = DateTime.UtcNow.Date;

        // FEFO:
        // 1. Pomijamy przeterminowane produkty (DataWaznosci < dziś)
        // 2. Najpierw produkty posiadające datę ważności (od najkrótszej do najdłuższej)
        // 3. Produkty bez terminu ważności na końcu
        // 4. Przy równej dacie preferujemy większy stan magazynowy
        var posortowane = dostepne
            .Where(p => p.IloscNaStanie > 0 && (p.DataWaznosci is null || p.DataWaznosci.Value.Date >= dzis))
            .OrderBy(p => p.DataWaznosci is null ? 1 : 0)
            .ThenBy(p => p.DataWaznosci ?? DateTime.MaxValue)
            .ThenByDescending(p => p.IloscNaStanie)
            .ToList();

        var dobrane = new List<PozycjaDoboruDto>();
        var pozostalo = Math.Max(0, zadanaIlosc);
        var zmienionoStan = false;

        foreach (var produkt in posortowane)
        {
            if (pozostalo <= 0) break;

            var iloscDoPobrania = Math.Min(produkt.IloscNaStanie, pozostalo);
            if (iloscDoPobrania <= 0) continue;

            dobrane.Add(new PozycjaDoboruDto(
                produkt.Id.ToString(),
                produkt.Nazwa,
                iloscDoPobrania,
                produkt.DataWaznosci));

            if (odejmijZeStanu)
            {
                produkt.IloscNaStanie -= iloscDoPobrania;
                zmienionoStan = true;
            }

            pozostalo -= iloscDoPobrania;
        }

        var lacznieDobrano = zadanaIlosc - pozostalo;
        var brakujaca = Math.Max(0, pozostalo);
        var pelnePokrycie = brakujaca == 0 && lacznieDobrano > 0;

        string podsumowanie;
        if (lacznieDobrano == 0)
        {
            podsumowanie = $"Brak dostępnych (nieprzeterminowanych) produktów w kategorii '{kategoriaNazwa}'.";
        }
        else if (pelnePokrycie)
        {
            podsumowanie = $"Algorytm FEFO dobrał {lacznieDobrano}/{zadanaIlosc} szt. ({dobrane.Count} prod.) z kategorii '{kategoriaNazwa}' (priorytet: najkrótsza data ważności).";
        }
        else
        {
            podsumowanie = $"Częściowe pokrycie FEFO: dobrano {lacznieDobrano}/{zadanaIlosc} szt. z kategorii '{kategoriaNazwa}' (brakuje {brakujaca} szt. na stanie).";
        }

        var wynik = new WynikDoboruDto(
            kategoriaNazwa,
            zadanaIlosc,
            lacznieDobrano,
            brakujaca,
            pelnePokrycie,
            podsumowanie,
            dobrane);

        return (wynik, zmienionoStan);
    }
}
