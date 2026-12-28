using BankZywnosci.DTOs;
using BankZywnosci.Models;
using BankZywnosci.Repositories.Interfaces;
using BankZywnosci.Services.Interfaces;

namespace BankZywnosci.Services;

public class RuchMagazynowyService(IRuchMagazynowyRepository ruchMagazynowyRepository) : IRuchMagazynowyService
{
    public Task ZarejestrujPrzyjecieAsync(Produkt produkt, int iloscPrzyjeta, string operatorNazwa)
    {
        if (iloscPrzyjeta <= 0) return Task.CompletedTask;

        var ruch = new RuchMagazynowy
        {
            DataOperacji = DateTime.UtcNow,
            TypOperacji = TypRuchuMagazynowego.Przyjecie,
            Kategoria = string.IsNullOrWhiteSpace(produkt.Kategoria) ? "Jedzenie" : produkt.Kategoria,
            ProduktId = produkt.Id.ToString(),
            NazwaProduktu = produkt.Nazwa,
            Ilosc = iloscPrzyjeta,
            DataWaznosci = produkt.DataWaznosci,
            Odbiorca = null,
            Operator = NormalizujOperatora(operatorNazwa),
            ZapotrzebowanieId = null
        };

        return ruchMagazynowyRepository.DodajAsync(ruch);
    }

    public Task ZarejestrujWydaniaAsync(
        Zapotrzebowanie zapotrzebowanie,
        IEnumerable<PozycjaDoboruDto> wydanePozycje,
        string operatorNazwa)
    {
        var czasOperacji = DateTime.UtcNow;
        var kategoria = string.IsNullOrWhiteSpace(zapotrzebowanie.Kategoria) ? "Jedzenie" : zapotrzebowanie.Kategoria;
        var znormalizowanyOperator = NormalizujOperatora(operatorNazwa);
        var zapotrzebowanieId = zapotrzebowanie.Id.ToString();

        var ruchy = wydanePozycje
            .Where(p => p.Ilosc > 0)
            .Select(p => new RuchMagazynowy
            {
                DataOperacji = czasOperacji,
                TypOperacji = TypRuchuMagazynowego.Wydanie,
                Kategoria = kategoria,
                ProduktId = p.ProduktId,
                NazwaProduktu = p.NazwaProduktu,
                Ilosc = p.Ilosc,
                DataWaznosci = p.DataWaznosci,
                Odbiorca = zapotrzebowanie.Odbiorca,
                Operator = znormalizowanyOperator,
                ZapotrzebowanieId = zapotrzebowanieId
            })
            .ToList();

        return ruchy.Count == 0
            ? Task.CompletedTask
            : ruchMagazynowyRepository.DodajWieleAsync(ruchy);
    }

    private static string NormalizujOperatora(string? operatorNazwa) =>
        string.IsNullOrWhiteSpace(operatorNazwa) ? "Nieznany" : operatorNazwa.Trim();
}

