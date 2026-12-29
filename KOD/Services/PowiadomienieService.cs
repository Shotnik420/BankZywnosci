using BankZywnosci.DTOs;
using BankZywnosci.Models;
using BankZywnosci.Repositories.Interfaces;
using BankZywnosci.Services.Interfaces;
using MongoDB.Bson;

namespace BankZywnosci.Services;

public class PowiadomienieService(IPowiadomienieRepository powiadomienieRepository) : IPowiadomienieService
{
    public async Task<List<PowiadomienieDto>> PobierzDlaOrganizacjiAsync(string nazwaOrganizacji)
    {
        var lista = await powiadomienieRepository.PobierzDlaOrganizacjiAsync(nazwaOrganizacji);
        return lista.Select(p => new PowiadomienieDto(
            p.Id.ToString(),
            p.ZapotrzebowanieId,
            p.Typ,
            p.Tresc,
            p.Przeczytane,
            p.DataUtworzenia)).ToList();
    }

    public async Task WyslijPowiadomienieOEdycjiAsync(Zapotrzebowanie zapotrzebowanie, string opisZmiany)
    {
        var cel = OpisZapotrzebowania(zapotrzebowanie);
        var powiadomienie = new Powiadomienie
        {
            OdbiorcaOrganizacja = zapotrzebowanie.Odbiorca,
            OdbiorcaLogin = zapotrzebowanie.OdbiorcaLogin,
            ZapotrzebowanieId = zapotrzebowanie.Id.ToString(),
            Typ = "Edycja",
            Tresc = $"Koordynator zaktualizował Twoje zapotrzebowanie ({cel}). {opisZmiany}",
            Przeczytane = false,
            DataUtworzenia = DateTime.UtcNow
        };

        await powiadomienieRepository.DodajAsync(powiadomienie);
    }

    public async Task WyslijPowiadomienieOZmianieStatusuAsync(Zapotrzebowanie zapotrzebowanie, string? dodatkowyOpis = null)
    {
        var nazwaStatusu = PobierzNazweStatusu(zapotrzebowanie.StanRealizacji);
        var cel = OpisZapotrzebowania(zapotrzebowanie);
        var szczegoly = string.IsNullOrWhiteSpace(dodatkowyOpis) ? string.Empty : $" {dodatkowyOpis}";

        var powiadomienie = new Powiadomienie
        {
            OdbiorcaOrganizacja = zapotrzebowanie.Odbiorca,
            OdbiorcaLogin = zapotrzebowanie.OdbiorcaLogin,
            ZapotrzebowanieId = zapotrzebowanie.Id.ToString(),
            Typ = "ZmianaStatusu",
            Tresc = $"Zmiana statusu zapotrzebowania ({cel}) -> {nazwaStatusu}.{szczegoly}",
            Przeczytane = false,
            DataUtworzenia = DateTime.UtcNow
        };

        await powiadomienieRepository.DodajAsync(powiadomienie);
    }

    public async Task<ServiceResult> OznaczJakoPrzeczytaneAsync(string id, string nazwaOrganizacji)
    {
        if (!ObjectId.TryParse(id, out var objectId))
            return ServiceResult.Fail(ServiceErrorType.BadRequest, "Nieprawidłowy identyfikator powiadomienia.");

        var powiadomienie = await powiadomienieRepository.PobierzPoIdAsync(objectId);
        if (powiadomienie is null)
            return ServiceResult.Fail(ServiceErrorType.NotFound, "Nie znaleziono powiadomienia.");

        if (powiadomienie.OdbiorcaOrganizacja != nazwaOrganizacji)
            return ServiceResult.Fail(ServiceErrorType.Forbidden, "Brak dostępu do tego powiadomienia.");

        powiadomienie.Przeczytane = true;
        await powiadomienieRepository.ZapiszZmianyAsync();
        return ServiceResult.Ok();
    }

    public async Task OznaczWszystkieJakoPrzeczytaneAsync(string nazwaOrganizacji)
    {
        var lista = await powiadomienieRepository.PobierzDlaOrganizacjiAsync(nazwaOrganizacji);
        var zmieniono = false;
        foreach (var p in lista.Where(x => !x.Przeczytane))
        {
            p.Przeczytane = true;
            zmieniono = true;
        }

        if (zmieniono)
        {
            await powiadomienieRepository.ZapiszZmianyAsync();
        }
    }

    private static string OpisZapotrzebowania(Zapotrzebowanie z) =>
        !string.IsNullOrWhiteSpace(z.Kategoria)
            ? $"kategoria: '{z.Kategoria}', ilość: {z.Ilosc} szt."
            : $"'{z.NazwaProduktu}', ilość: {z.Ilosc} szt.";

    private static string PobierzNazweStatusu(int stan) => (StatusRealizacji)stan switch
    {
        StatusRealizacji.Zlozone => "Złożone",
        StatusRealizacji.Zaakceptowane => "Zaakceptowane (w realizacji)",
        StatusRealizacji.DoOdbioru => "Do odbioru",
        StatusRealizacji.Odrzucone => "Odrzucone",
        StatusRealizacji.Zrealizowane => "Zrealizowane",
        StatusRealizacji.Anulowane => "Anulowane",
        _ => "Nieznany"
    };
}
