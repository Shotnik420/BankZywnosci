using BankZywnosci.DTOs;
using BankZywnosci.Models;
using BankZywnosci.Repositories.Interfaces;
using BankZywnosci.Services.Interfaces;

namespace BankZywnosci.Services;

public class ProduktService(
    IProduktRepository produktRepository,
    IKategoriaRepository kategoriaRepository,
    IRuchMagazynowyService ruchMagazynowyService) : IProduktService
{
    public async Task<List<ProduktDto>> PobierzWszystkieAsync()
    {
        var produkty = await produktRepository.PobierzWszystkieAsync();
        return produkty
            .OrderBy(p => p.Kategoria)
            .ThenBy(p => p.DataWaznosci ?? DateTime.MaxValue)
            .Select(MapujDoDto)
            .ToList();
    }

    public async Task<List<KategoriaDto>> PobierzKategorieAsync()
    {
        var kategorie = await kategoriaRepository.PobierzWszystkieAsync();
        var produkty = await produktRepository.PobierzWszystkieAsync();
        var dzis = DateTime.UtcNow.Date;

        return kategorie.Select(k =>
        {
            var produktyWKategorii = produkty
                .Where(p => p.Kategoria == k.Nazwa && p.IloscNaStanie > 0 && (p.DataWaznosci is null || p.DataWaznosci.Value.Date >= dzis))
                .ToList();

            return new KategoriaDto(
                k.Id.ToString(),
                k.Nazwa,
                k.Opis,
                produktyWKategorii.Sum(p => p.IloscNaStanie),
                produktyWKategorii.Count);
        }).ToList();
    }

    public async Task<ServiceResult<ProduktDto>> PrzyjmijDarAsync(PrzyjecieDaruDto dto, string operatorNazwa)
    {
        if (string.IsNullOrWhiteSpace(dto.Nazwa))
            return ServiceResult<ProduktDto>.Fail(ServiceErrorType.BadRequest, "Nazwa produktu jest wymagana.");

        if (string.IsNullOrWhiteSpace(dto.Kategoria))
            return ServiceResult<ProduktDto>.Fail(ServiceErrorType.BadRequest, "Kategoria jest wymagana.");

        if (dto.Ilosc <= 0)
            return ServiceResult<ProduktDto>.Fail(ServiceErrorType.BadRequest, "Ilość musi być większa od zera.");

        var kategoriaNazwa = dto.Kategoria.Trim();
        var kategoria = await kategoriaRepository.PobierzPoNazwieAsync(kategoriaNazwa);
        if (kategoria is null)
            return ServiceResult<ProduktDto>.Fail(ServiceErrorType.BadRequest, $"Nieznana kategoria: '{kategoriaNazwa}'.");

        DateTime? dataWaznosci = dto.DataWaznosci?.Date;
        if (dataWaznosci.HasValue && dataWaznosci.Value < DateTime.UtcNow.Date)
            return ServiceResult<ProduktDto>.Fail(ServiceErrorType.BadRequest, "Nie można przyjąć przeterminowanego produktu.");

        var nazwa = dto.Nazwa.Trim();
        var wszystkie = await produktRepository.PobierzWszystkieAsync();

        // Jeśli istnieje już partia o tej samej nazwie, kategorii i dacie ważności — zwiększamy stan
        var istniejacaPartia = wszystkie.FirstOrDefault(p =>
            string.Equals(p.Nazwa, nazwa, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(p.Kategoria, kategoriaNazwa, StringComparison.OrdinalIgnoreCase) &&
            p.DataWaznosci?.Date == dataWaznosci);

        if (istniejacaPartia is not null)
        {
            istniejacaPartia.IloscNaStanie += dto.Ilosc;
            await produktRepository.ZapiszZmianyAsync();
            await ruchMagazynowyService.ZarejestrujPrzyjecieAsync(istniejacaPartia, dto.Ilosc, operatorNazwa);
            return ServiceResult<ProduktDto>.Ok(MapujDoDto(istniejacaPartia));
        }

        var nowyProdukt = new Produkt
        {
            Nazwa = nazwa,
            Kategoria = kategoriaNazwa,
            IloscNaStanie = dto.Ilosc,
            DataWaznosci = dataWaznosci
        };

        await produktRepository.DodajAsync(nowyProdukt);
        await ruchMagazynowyService.ZarejestrujPrzyjecieAsync(nowyProdukt, dto.Ilosc, operatorNazwa);
        return ServiceResult<ProduktDto>.Ok(MapujDoDto(nowyProdukt));
    }

    private static ProduktDto MapujDoDto(Produkt p) => new(
        p.Id.ToString(),
        p.Nazwa,
        p.Kategoria ?? "Jedzenie",
        p.IloscNaStanie,
        p.DataWaznosci);
}
