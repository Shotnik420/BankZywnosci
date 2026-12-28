using System.Globalization;
using System.Text;
using BankZywnosci.DTOs;
using BankZywnosci.Models;
using BankZywnosci.Repositories.Interfaces;
using BankZywnosci.Services.Interfaces;

namespace BankZywnosci.Services;

public class RaportPrzeplywuService(IRuchMagazynowyRepository ruchMagazynowyRepository) : IRaportPrzeplywuService
{
    private const char Separator = ';';

    public async Task<ServiceResult<PlikRaportuCsvDto>> GenerujRaportCsvAsync(FiltrRaportuPrzeplywuDto filtr)
    {
        if (!SprobujSparsowacDate(filtr.Od, out var sparsowanaOd))
            return ServiceResult<PlikRaportuCsvDto>.Fail(
                ServiceErrorType.BadRequest,
                "Nieprawidłowy format daty 'od'. Użyj formatu RRRR-MM-DD.");

        if (!SprobujSparsowacDate(filtr.Do, out var sparsowanaDo))
            return ServiceResult<PlikRaportuCsvDto>.Fail(
                ServiceErrorType.BadRequest,
                "Nieprawidłowy format daty 'do'. Użyj formatu RRRR-MM-DD.");

        var dataDo = sparsowanaDo ?? DateOnly.FromDateTime(DateTime.Now);
        var dataOd = sparsowanaOd ?? dataDo.AddDays(-30);

        if (dataOd > dataDo)
            return ServiceResult<PlikRaportuCsvDto>.Fail(
                ServiceErrorType.BadRequest,
                "Data początkowa (od) nie może być późniejsza niż data końcowa (do).");

        if (!SprobujZnormalizowacTypOperacji(filtr.TypOperacji, out var typOperacji))
            return ServiceResult<PlikRaportuCsvDto>.Fail(
                ServiceErrorType.BadRequest,
                "Nieprawidłowy typ operacji. Dozwolone wartości: Wszystkie, Przyjęcie, Wydanie.");

        var kategoria = string.IsNullOrWhiteSpace(filtr.Kategoria) ? null : filtr.Kategoria.Trim();

        var dataOdUtc = dataOd.ToDateTime(TimeOnly.MinValue, DateTimeKind.Local).ToUniversalTime();
        var dataDoExclusiveUtc = dataDo.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Local).ToUniversalTime();

        var ruchy = await ruchMagazynowyRepository.PobierzDoRaportuAsync(
            dataOdUtc,
            dataDoExclusiveUtc,
            kategoria,
            typOperacji);

        var zawartoscCsv = ZbudujCsv(ruchy);
        var nazwaPliku = $"raport-przeplywu-towarow_{dataOd:yyyy-MM-dd}_do_{dataDo:yyyy-MM-dd}.csv";

        return ServiceResult<PlikRaportuCsvDto>.Ok(new PlikRaportuCsvDto(zawartoscCsv, nazwaPliku));
    }

    private static byte[] ZbudujCsv(List<RuchMagazynowy> ruchy)
    {
        var sb = new StringBuilder();

        DodajWiersz(sb,
            "Data operacji",
            "Typ operacji",
            "Kategoria",
            "Produkt",
            "Ilość (szt.)",
            "Data ważności",
            "Odbiorca",
            "Operator");

        long laczniePrzyjeto = 0;
        long lacznieWydano = 0;

        foreach (var ruch in ruchy)
        {
            if (ruch.TypOperacji == TypRuchuMagazynowego.Przyjecie)
                laczniePrzyjeto += ruch.Ilosc;
            else if (ruch.TypOperacji == TypRuchuMagazynowego.Wydanie)
                lacznieWydano += ruch.Ilosc;

            var dataOperacji = DoCzasuLokalnego(ruch.DataOperacji)
                .ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
            var dataWaznosci = ruch.DataWaznosci.HasValue
                ? ruch.DataWaznosci.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                : string.Empty;
            var odbiorca = ruch.TypOperacji == TypRuchuMagazynowego.Wydanie
                ? (ruch.Odbiorca ?? string.Empty)
                : string.Empty;

            DodajWiersz(sb,
                dataOperacji,
                ruch.TypOperacji,
                ruch.Kategoria,
                ruch.NazwaProduktu,
                ruch.Ilosc.ToString(CultureInfo.InvariantCulture),
                dataWaznosci,
                odbiorca,
                ruch.Operator);
        }

        var bilans = laczniePrzyjeto - lacznieWydano;

        sb.Append("\r\n");
        DodajWiersz(sb, "Podsumowanie", "Ilość (szt.)", "", "", "", "", "", "");
        DodajWiersz(sb, "Łącznie przyjęto", laczniePrzyjeto.ToString(CultureInfo.InvariantCulture), "", "", "", "", "", "");
        DodajWiersz(sb, "Łącznie wydano", lacznieWydano.ToString(CultureInfo.InvariantCulture), "", "", "", "", "", "");
        DodajWiersz(sb, "Bilans", bilans.ToString(CultureInfo.InvariantCulture), "", "", "", "", "", "");

        var utf8ZBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
        var bom = utf8ZBom.GetPreamble();
        var dane = utf8ZBom.GetBytes(sb.ToString());
        var wynik = new byte[bom.Length + dane.Length];
        Buffer.BlockCopy(bom, 0, wynik, 0, bom.Length);
        Buffer.BlockCopy(dane, 0, wynik, bom.Length, dane.Length);
        return wynik;
    }

    private static void DodajWiersz(StringBuilder sb, params string?[] pola)
    {
        for (var i = 0; i < pola.Length; i++)
        {
            if (i > 0) sb.Append(Separator);
            sb.Append(EscapujPoleCsv(pola[i]));
        }
        sb.Append("\r\n");
    }

    private static string EscapujPoleCsv(string? wartosc)
    {
        if (string.IsNullOrEmpty(wartosc))
            return string.Empty;

        var wymagaCudzyslowu = wartosc.Contains(Separator)
            || wartosc.Contains('"')
            || wartosc.Contains('\r')
            || wartosc.Contains('\n');

        if (!wymagaCudzyslowu)
            return wartosc;

        return $"\"{wartosc.Replace("\"", "\"\"")}\"";
    }

    private static DateTime DoCzasuLokalnego(DateTime dt) => dt.Kind switch
    {
        DateTimeKind.Local => dt,
        DateTimeKind.Utc => dt.ToLocalTime(),
        _ => DateTime.SpecifyKind(dt, DateTimeKind.Utc).ToLocalTime()
    };

    private static bool SprobujSparsowacDate(string? wartosc, out DateOnly? wynik)
    {
        if (string.IsNullOrWhiteSpace(wartosc))
        {
            wynik = null;
            return true;
        }

        if (DateOnly.TryParseExact(wartosc.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var data))
        {
            wynik = data;
            return true;
        }

        wynik = null;
        return false;
    }

    private static bool SprobujZnormalizowacTypOperacji(string? wartosc, out string? wynik)
    {
        if (string.IsNullOrWhiteSpace(wartosc))
        {
            wynik = null;
            return true;
        }

        var oczyszczona = wartosc.Trim();
        if (string.Equals(oczyszczona, "Wszystkie", StringComparison.OrdinalIgnoreCase))
        {
            wynik = null;
            return true;
        }

        if (string.Equals(oczyszczona, TypRuchuMagazynowego.Przyjecie, StringComparison.OrdinalIgnoreCase)
            || string.Equals(oczyszczona, "Przyjecie", StringComparison.OrdinalIgnoreCase))
        {
            wynik = TypRuchuMagazynowego.Przyjecie;
            return true;
        }

        if (string.Equals(oczyszczona, TypRuchuMagazynowego.Wydanie, StringComparison.OrdinalIgnoreCase))
        {
            wynik = TypRuchuMagazynowego.Wydanie;
            return true;
        }

        wynik = null;
        return false;
    }
}

