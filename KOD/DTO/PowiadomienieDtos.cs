namespace BankZywnosci.DTOs;

public record PowiadomienieDto(
    string Id,
    string ZapotrzebowanieId,
    string Typ,
    string Tresc,
    bool Przeczytane,
    DateTime DataUtworzenia);

public record ProduktAlertDto(
    string ProduktId,
    string Nazwa,
    int IloscNaStanie,
    DateTime DataWaznosci,
    int DniDoKonca,
    bool CzyPrzeterminowany);
public record PrzypiszUtylizacjeRequest(
    string ProduktId,
    string NazwaProduktu,
    int IloscNaStanie,
    string MagazynierLogin);