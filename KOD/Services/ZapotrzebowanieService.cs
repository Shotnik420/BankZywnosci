using BankZywnosci.DTOs;
using BankZywnosci.Models;
using BankZywnosci.Repositories.Interfaces;
using BankZywnosci.Services.Interfaces;
using MongoDB.Bson;

namespace BankZywnosci.Services;

public class ZapotrzebowanieService(
    IZapotrzebowanieRepository zapotrzebowanieRepository,
    IUserRepository userRepository,
    IKategoriaRepository kategoriaRepository,
    IDoborAsortymentuService doborAsortymentuService,
    IPowiadomienieService powiadomienieService,
    IRuchMagazynowyService ruchMagazynowyService) : IZapotrzebowanieService
{
    public async Task<List<ZapotrzebowanieDto>> PobierzDlaUzytkownikaAsync(string login, string rola, string nazwaOrganizacji)
    {
        List<Zapotrzebowanie> lista = rola switch
        {
            RoleUzytkownika.Koordynator => await zapotrzebowanieRepository.PobierzWszystkieAsync(),
            RoleUzytkownika.Magazynier => await zapotrzebowanieRepository.PobierzDlaMagazynieraAsync(login),
            _ => await zapotrzebowanieRepository.PobierzDlaOrganizacjiAsync(nazwaOrganizacji)
        };

        return lista.Select(MapujDoDto).ToList();
    }

    public async Task<ServiceResult<ZapotrzebowanieDto>> UtworzAsync(
        NoweZapotrzebowanieDto dto,
        string login,
        string nazwaOrganizacji)
    {
        if (string.IsNullOrWhiteSpace(dto.Kategoria))
            return ServiceResult<ZapotrzebowanieDto>.Fail(ServiceErrorType.BadRequest, "Kategoria jest wymagana.");

        if (dto.Ilosc <= 0)
            return ServiceResult<ZapotrzebowanieDto>.Fail(ServiceErrorType.BadRequest, "Ilość musi być większa od zera.");

        var kategoriaNazwa = dto.Kategoria.Trim();
        var kategoria = await kategoriaRepository.PobierzPoNazwieAsync(kategoriaNazwa);
        if (kategoria is null)
            return ServiceResult<ZapotrzebowanieDto>.Fail(ServiceErrorType.BadRequest, $"Nieznana kategoria: '{kategoriaNazwa}'.");

        // Automatyczny dobór produktów ze stanu magazynowego (algorytm FEFO)
        var wynikDoboru = await doborAsortymentuService.DobierzProduktyAsync(kategoriaNazwa, dto.Ilosc);

        var zapotrzebowanie = new Zapotrzebowanie
        {
            Odbiorca = nazwaOrganizacji,
            OdbiorcaLogin = login,
            Kategoria = kategoriaNazwa,
            NazwaProduktu = ZbudujOpisProduktow(kategoriaNazwa, wynikDoboru.DobraneProdukty),
            Ilosc = dto.Ilosc,
            LacznieDobrano = wynikDoboru.LacznieDobrano,
            PodsumowanieDoboru = wynikDoboru.Podsumowanie,
            DobraneProdukty = MapujPozycjeDoEncji(wynikDoboru.DobraneProdukty),
            StanRealizacji = (int)StatusRealizacji.Zlozone,
            DataUtworzenia = DateTime.UtcNow
        };

        await zapotrzebowanieRepository.DodajAsync(zapotrzebowanie);
        return ServiceResult<ZapotrzebowanieDto>.Ok(MapujDoDto(zapotrzebowanie));
    }

    public async Task<ServiceResult<ZapotrzebowanieDto>> EdytujAsync(string id, EdycjaZapotrzebowaniaDto dto)
    {
        if (!ObjectId.TryParse(id, out var objectId))
            return ServiceResult<ZapotrzebowanieDto>.Fail(ServiceErrorType.BadRequest, "Nieprawidłowy identyfikator zapotrzebowania.");

        if (string.IsNullOrWhiteSpace(dto.Kategoria))
            return ServiceResult<ZapotrzebowanieDto>.Fail(ServiceErrorType.BadRequest, "Kategoria jest wymagana.");

        if (dto.Ilosc <= 0)
            return ServiceResult<ZapotrzebowanieDto>.Fail(ServiceErrorType.BadRequest, "Ilość musi być większa od zera.");

        var kategoriaNazwa = dto.Kategoria.Trim();
        var kategoria = await kategoriaRepository.PobierzPoNazwieAsync(kategoriaNazwa);
        if (kategoria is null)
            return ServiceResult<ZapotrzebowanieDto>.Fail(ServiceErrorType.BadRequest, $"Nieznana kategoria: '{kategoriaNazwa}'.");

        var zap = await zapotrzebowanieRepository.PobierzPoIdAsync(objectId);
        if (zap is null)
            return ServiceResult<ZapotrzebowanieDto>.Fail(ServiceErrorType.NotFound, "Nie znaleziono zapotrzebowania.");

        var zmiany = new List<string>();
        var staraKategoria = zap.Kategoria ?? zap.NazwaProduktu;
        if (staraKategoria != kategoriaNazwa)
            zmiany.Add($"kategoria: '{staraKategoria}' -> '{kategoriaNazwa}'");
        if (zap.Ilosc != dto.Ilosc)
            zmiany.Add($"ilość: {zap.Ilosc} -> {dto.Ilosc}");
        if (!string.IsNullOrWhiteSpace(dto.KomentarzKoordynatora))
            zmiany.Add($"uwaga: {dto.KomentarzKoordynatora.Trim()}");

        // Ponowny dobór produktów algorytmem FEFO po zmianie kategorii/ilości
        var wynikDoboru = await doborAsortymentuService.DobierzProduktyAsync(kategoriaNazwa, dto.Ilosc);

        zap.Kategoria = kategoriaNazwa;
        zap.Ilosc = dto.Ilosc;
        zap.LacznieDobrano = wynikDoboru.LacznieDobrano;
        zap.PodsumowanieDoboru = wynikDoboru.Podsumowanie;
        zap.DobraneProdukty = MapujPozycjeDoEncji(wynikDoboru.DobraneProdukty);
        zap.NazwaProduktu = ZbudujOpisProduktow(kategoriaNazwa, wynikDoboru.DobraneProdukty);
        zap.KomentarzKoordynatora = string.IsNullOrWhiteSpace(dto.KomentarzKoordynatora)
            ? zap.KomentarzKoordynatora
            : dto.KomentarzKoordynatora.Trim();
        zap.DataAktualizacji = DateTime.UtcNow;

        await zapotrzebowanieRepository.ZapiszZmianyAsync();

        var opisZmiany = zmiany.Count > 0 ? $"Zmiany: {string.Join(", ", zmiany)}." : "Zapisano zaktualizowane dane.";
        await powiadomienieService.WyslijPowiadomienieOEdycjiAsync(zap, $"{opisZmiany} {wynikDoboru.Podsumowanie}");

        return ServiceResult<ZapotrzebowanieDto>.Ok(MapujDoDto(zap));
    }

    public async Task<ServiceResult<ZapotrzebowanieDto>> AkceptujAsync(string id, AkceptacjaZapotrzebowaniaDto dto, string operatorNazwa)
    {
        if (!ObjectId.TryParse(id, out var objectId))
            return ServiceResult<ZapotrzebowanieDto>.Fail(ServiceErrorType.BadRequest, "Nieprawidłowy identyfikator zapotrzebowania.");

        if (string.IsNullOrWhiteSpace(dto.MagazynierLogin))
            return ServiceResult<ZapotrzebowanieDto>.Fail(ServiceErrorType.BadRequest, "Do akceptacji wymagane jest przypisanie magazyniera.");

        var zap = await zapotrzebowanieRepository.PobierzPoIdAsync(objectId);
        if (zap is null)
            return ServiceResult<ZapotrzebowanieDto>.Fail(ServiceErrorType.NotFound, "Nie znaleziono zapotrzebowania.");

        if (zap.StanRealizacji != (int)StatusRealizacji.Zlozone)
            return ServiceResult<ZapotrzebowanieDto>.Fail(ServiceErrorType.BadRequest, "Zaakceptować można tylko zapotrzebowanie w stanie 'Złożone'.");

        var magazynier = await userRepository.PobierzPoLoginieAsync(dto.MagazynierLogin.Trim());
        if (magazynier is null || magazynier.Rola != RoleUzytkownika.Magazynier)
            return ServiceResult<ZapotrzebowanieDto>.Fail(ServiceErrorType.BadRequest, "Wybrany magazynier nie istnieje.");

        var kategoriaNazwa = string.IsNullOrWhiteSpace(zap.Kategoria) ? "Jedzenie" : zap.Kategoria;

        // Rezerwacja i zdjęcie dobranych produktów ze stanu magazynowego wg algorytmu FEFO
        var wynikDoboru = await doborAsortymentuService.ZarezerwujZeStanuAsync(kategoriaNazwa, zap.Ilosc);
        if (wynikDoboru.LacznieDobrano == 0)
            return ServiceResult<ZapotrzebowanieDto>.Fail(ServiceErrorType.BadRequest, $"Brak dostępnych produktów w kategorii '{kategoriaNazwa}' do realizacji zapotrzebowania.");

        zap.Kategoria = kategoriaNazwa;
        zap.LacznieDobrano = wynikDoboru.LacznieDobrano;
        zap.PodsumowanieDoboru = wynikDoboru.Podsumowanie;
        zap.DobraneProdukty = MapujPozycjeDoEncji(wynikDoboru.DobraneProdukty);
        zap.NazwaProduktu = ZbudujOpisProduktow(kategoriaNazwa, wynikDoboru.DobraneProdukty);
        zap.PrzypisanyMagazynier = magazynier.Login;
        zap.PrzypisanyMagazynierNazwa = magazynier.NazwaOrganizacji;
        zap.StanRealizacji = (int)StatusRealizacji.Zaakceptowane;
        zap.KomentarzKoordynatora = string.IsNullOrWhiteSpace(dto.KomentarzKoordynatora)
            ? zap.KomentarzKoordynatora
            : dto.KomentarzKoordynatora.Trim();
        zap.DataAktualizacji = DateTime.UtcNow;

        await zapotrzebowanieRepository.ZapiszZmianyAsync();

        await ruchMagazynowyService.ZarejestrujWydaniaAsync(zap, wynikDoboru.DobraneProdukty, operatorNazwa);

        var listaPozycji = string.Join(", ", wynikDoboru.DobraneProdukty.Select(p => $"{p.NazwaProduktu} x{p.Ilosc}"));
        var opis = $"Przypisany magazynier: {magazynier.NazwaOrganizacji}. Dobrane produkty: {listaPozycji}.";
        if (!string.IsNullOrWhiteSpace(dto.KomentarzKoordynatora))
            opis += $" Uwaga: {dto.KomentarzKoordynatora.Trim()}";

        await powiadomienieService.WyslijPowiadomienieOZmianieStatusuAsync(zap, opis);

        return ServiceResult<ZapotrzebowanieDto>.Ok(MapujDoDto(zap));
    }

    public async Task<ServiceResult<ZapotrzebowanieDto>> OdrzucAsync(string id, OdrzucenieZapotrzebowaniaDto dto)
    {
        if (!ObjectId.TryParse(id, out var objectId))
            return ServiceResult<ZapotrzebowanieDto>.Fail(ServiceErrorType.BadRequest, "Nieprawidłowy identyfikator zapotrzebowania.");

        var zap = await zapotrzebowanieRepository.PobierzPoIdAsync(objectId);
        if (zap is null)
            return ServiceResult<ZapotrzebowanieDto>.Fail(ServiceErrorType.NotFound, "Nie znaleziono zapotrzebowania.");

        zap.StanRealizacji = (int)StatusRealizacji.Odrzucone;
        zap.KomentarzKoordynatora = string.IsNullOrWhiteSpace(dto.Powod)
            ? "Odrzucono przez koordynatora."
            : dto.Powod.Trim();
        zap.DataAktualizacji = DateTime.UtcNow;

        await zapotrzebowanieRepository.ZapiszZmianyAsync();

        await powiadomienieService.WyslijPowiadomienieOZmianieStatusuAsync(zap, $"Powód: {zap.KomentarzKoordynatora}");

        return ServiceResult<ZapotrzebowanieDto>.Ok(MapujDoDto(zap));
    }

    public async Task<ServiceResult<ZapotrzebowanieDto>> ZmienStanAsync(string id, ZmianaStanuDto dto, string login, string rola)
    {
        if (!ObjectId.TryParse(id, out var objectId))
            return ServiceResult<ZapotrzebowanieDto>.Fail(ServiceErrorType.BadRequest, "Nieprawidłowy identyfikator zapotrzebowania.");

        if (!Enum.IsDefined(typeof(StatusRealizacji), dto.StanRealizacji))
            return ServiceResult<ZapotrzebowanieDto>.Fail(ServiceErrorType.BadRequest, "Nieprawidłowy status realizacji.");

        var zap = await zapotrzebowanieRepository.PobierzPoIdAsync(objectId);
        if (zap is null)
            return ServiceResult<ZapotrzebowanieDto>.Fail(ServiceErrorType.NotFound, "Nie znaleziono zapotrzebowania.");

        if (rola == RoleUzytkownika.Magazynier && zap.PrzypisanyMagazynier != login)
            return ServiceResult<ZapotrzebowanieDto>.Fail(ServiceErrorType.Forbidden, "Magazynier może aktualizować tylko przypisane do siebie zapotrzebowania.");

        zap.StanRealizacji = dto.StanRealizacji;
        if (!string.IsNullOrWhiteSpace(dto.Komentarz))
            zap.KomentarzKoordynatora = dto.Komentarz.Trim();
        zap.DataAktualizacji = DateTime.UtcNow;

        await zapotrzebowanieRepository.ZapiszZmianyAsync();

        await powiadomienieService.WyslijPowiadomienieOZmianieStatusuAsync(zap, dto.Komentarz);

        return ServiceResult<ZapotrzebowanieDto>.Ok(MapujDoDto(zap));
    }

    private static List<PozycjaZapotrzebowania> MapujPozycjeDoEncji(List<PozycjaDoboruDto> pozycje) =>
        pozycje.Select(p => new PozycjaZapotrzebowania
        {
            ProduktId = p.ProduktId,
            NazwaProduktu = p.NazwaProduktu,
            Ilosc = p.Ilosc,
            DataWaznosci = p.DataWaznosci
        }).ToList();

    private static string ZbudujOpisProduktow(string kategoria, List<PozycjaDoboruDto> pozycje) =>
        pozycje.Count == 0
            ? $"{kategoria} (brak na stanie)"
            : string.Join(", ", pozycje.Select(p => $"{p.NazwaProduktu} x{p.Ilosc}"));

    private static ZapotrzebowanieDto MapujDoDto(Zapotrzebowanie z)
    {
        var pozycje = (z.DobraneProdukty ?? [])
            .Select(p => new PozycjaDoboruDto(p.ProduktId, p.NazwaProduktu, p.Ilosc, p.DataWaznosci))
            .ToList();

        return new ZapotrzebowanieDto(
            z.Id.ToString(),
            z.Odbiorca,
            string.IsNullOrWhiteSpace(z.Kategoria) ? "Jedzenie" : z.Kategoria,
            z.NazwaProduktu,
            z.Ilosc,
            z.LacznieDobrano ?? pozycje.Sum(p => p.Ilosc),
            z.PodsumowanieDoboru,
            pozycje,
            z.StanRealizacji,
            z.PrzypisanyMagazynier,
            z.PrzypisanyMagazynierNazwa,
            z.KomentarzKoordynatora,
            z.DataUtworzenia,
            z.DataAktualizacji);
    }
    public async Task<ServiceResult<ZapotrzebowanieDto>> AnulujAsync(
    string id,
    AnulowanieZapotrzebowaniaDto? dto,
    string login,
    string nazwaOrganizacji)
    {
    if (!ObjectId.TryParse(id, out var objectId))
        return ServiceResult<ZapotrzebowanieDto>.Fail(ServiceErrorType.BadRequest, "Nieprawidłowy identyfikator zapotrzebowania.");

    var zap = await zapotrzebowanieRepository.PobierzPoIdAsync(objectId);
    if (zap is null)
        return ServiceResult<ZapotrzebowanieDto>.Fail(ServiceErrorType.NotFound, "Nie znaleziono zapotrzebowania.");

    var nalezyDoOrganizacji =
        (!string.IsNullOrWhiteSpace(zap.OdbiorcaLogin) && zap.OdbiorcaLogin == login) ||
        (!string.IsNullOrWhiteSpace(nazwaOrganizacji) && zap.Odbiorca == nazwaOrganizacji);

    if (!nalezyDoOrganizacji)
        return ServiceResult<ZapotrzebowanieDto>.Fail(ServiceErrorType.Forbidden, "Możesz anulować tylko zapotrzebowanie swojej organizacji.");

    if (zap.StanRealizacji != (int)StatusRealizacji.Zlozone)
        return ServiceResult<ZapotrzebowanieDto>.Fail(ServiceErrorType.BadRequest, "Anulować można tylko zapotrzebowanie w stanie 'Złożone'.");

    zap.StanRealizacji = (int)StatusRealizacji.Anulowane;
    zap.KomentarzKoordynatora = string.IsNullOrWhiteSpace(dto?.Powod)
        ? "Anulowano przez organizację."
        : $"Anulowano przez organizację: {dto.Powod.Trim()}";
    zap.DataAktualizacji = DateTime.UtcNow;

    await zapotrzebowanieRepository.ZapiszZmianyAsync();

    await powiadomienieService.WyslijPowiadomienieOZmianieStatusuAsync(zap, zap.KomentarzKoordynatora);

    return ServiceResult<ZapotrzebowanieDto>.Ok(MapujDoDto(zap));
    }
}
