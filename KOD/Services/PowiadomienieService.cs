using BankZywnosci.DTOs;
using BankZywnosci.Models;
using BankZywnosci.Repositories;
using BankZywnosci.Repositories.Interfaces;
using BankZywnosci.Services.Interfaces;
using MongoDB.Bson;

namespace BankZywnosci.Services;

public class PowiadomienieService(
    IPowiadomienieRepository powiadomienieRepository,
    IProduktRepository produktRepository,
    IUserRepository userRepository) : IPowiadomienieService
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

    public async Task<List<ProduktAlertDto>> PobierzAlertyWaznosciDlaKoordynatoraAsync(int dniWyprzedzenia = 7)
    {
        var dzis = DateTime.UtcNow.Date;
        var granica = dzis.AddDays(dniWyprzedzenia);

        var produkty = await produktRepository.PobierzWszystkieAsync();

        return produkty
            .Where(p => p.DataWaznosci.HasValue && p.DataWaznosci.Value.Date <= granica && p.IloscNaStanie > 0)
            .OrderBy(p => p.DataWaznosci!.Value)
            .Select(p => new ProduktAlertDto(
                ProduktId: p.Id.ToString(),
                Nazwa: p.Nazwa,
                IloscNaStanie: p.IloscNaStanie,
                DataWaznosci: p.DataWaznosci!.Value,
                DniDoKonca: (p.DataWaznosci.Value.Date - dzis).Days,
                CzyPrzeterminowany: p.DataWaznosci.Value.Date < dzis
            ))
            .ToList();
    }

    public async Task<ServiceResult> PrzypiszUtylizacjeAsync(PrzypiszUtylizacjeRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.MagazynierLogin))
            return ServiceResult.Fail(ServiceErrorType.BadRequest, "Wybierz magazyniera.");

        var magazynier = await userRepository.PobierzPoLoginieAsync(request.MagazynierLogin);
        if (magazynier is null)
            return ServiceResult.Fail(ServiceErrorType.NotFound, "Nie znaleziono wybranego magazyniera.");

        var powiadomienie = new Powiadomienie
        {
            OdbiorcaOrganizacja = magazynier.NazwaOrganizacji,
            OdbiorcaLogin = magazynier.Login,
            ZapotrzebowanieId = request.ProduktId,
            Typ = "Utylizacja",
            Tresc = $"Zlecenie utylizacji: '{request.NazwaProduktu}' ({request.IloscNaStanie} szt.) – produkt po terminie przydatności.",
            Przeczytane = false,
            DataUtworzenia = DateTime.UtcNow
        };

        await powiadomienieRepository.DodajAsync(powiadomienie);
        return ServiceResult.Ok();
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
        _ => "Nieznany"
    };
    public async Task<ServiceResult> PotwierdzUtylizacjeAsync(string powiadomienieId, string nazwaOrganizacji)
    {
        if (!ObjectId.TryParse(powiadomienieId, out var objectId))
            return ServiceResult.Fail(ServiceErrorType.BadRequest, "Nieprawidłowy identyfikator powiadomienia.");

        var powiadomienie = await powiadomienieRepository.PobierzPoIdAsync(objectId);
        if (powiadomienie is null)
            return ServiceResult.Fail(ServiceErrorType.NotFound, "Nie znaleziono powiadomienia.");

        if (powiadomienie.OdbiorcaOrganizacja != nazwaOrganizacji)
            return ServiceResult.Fail(ServiceErrorType.Forbidden, "Brak dostępu do tego powiadomienia.");

        // Usuń produkt z magazynu, jeśli mamy jego ID
        if (ObjectId.TryParse(powiadomienie.ZapotrzebowanieId, out var produktId))
        {
            var produkt = await produktRepository.PobierzPoIdAsync(produktId);
            if (produkt is not null)
            {
                await produktRepository.UsunAsync(produkt);
            }
        }

        // Usuń powiadomienie z bazy
        await powiadomienieRepository.UsunAsync(powiadomienie);

        return ServiceResult.Ok();
    }
}