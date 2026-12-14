namespace BankZywnosci.DTOs;

public record PowiadomienieDto(
    string Id,
    string ZapotrzebowanieId,
    string Typ,
    string Tresc,
    bool Przeczytane,
    DateTime DataUtworzenia);
