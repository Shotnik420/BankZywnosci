namespace BankZywnosci.DTOs;

public record KategoriaDto(string Id, string Nazwa, string Opis, int DostepnaIlosc, int LiczbaProduktow);

public record ProduktDto(string Id, string Nazwa, string Kategoria, int IloscNaStanie, DateTime? DataWaznosci);

public record PrzyjecieDaruDto(string Nazwa, string Kategoria, int Ilosc, DateTime? DataWaznosci);

public record PozycjaDoboruDto(string ProduktId, string NazwaProduktu, int Ilosc, DateTime? DataWaznosci);

public record WynikDoboruDto(
    string Kategoria,
    int ZadanaIlosc,
    int LacznieDobrano,
    int BrakujacaIlosc,
    bool PelnePokrycie,
    string Podsumowanie,
    List<PozycjaDoboruDto> DobraneProdukty);

public record PodgladDoboruDto(string Kategoria, int Ilosc);

public record NoweZapotrzebowanieDto(string Kategoria, int Ilosc);

public record EdycjaZapotrzebowaniaDto(string Kategoria, int Ilosc, string? KomentarzKoordynatora);

public record AkceptacjaZapotrzebowaniaDto(string MagazynierLogin, string? KomentarzKoordynatora);

public record OdrzucenieZapotrzebowaniaDto(string? Powod);

public record ZmianaStanuDto(int StanRealizacji, string? Komentarz);

public record ZapotrzebowanieDto(
    string Id,
    string Odbiorca,
    string Kategoria,
    string NazwaProduktu,
    int Ilosc,
    int LacznieDobrano,
    string? PodsumowanieDoboru,
    List<PozycjaDoboruDto> DobraneProdukty,
    int StanRealizacji,
    string? PrzypisanyMagazynier,
    string? PrzypisanyMagazynierNazwa,
    string? KomentarzKoordynatora,
    DateTime DataUtworzenia,
    DateTime? DataAktualizacji);
