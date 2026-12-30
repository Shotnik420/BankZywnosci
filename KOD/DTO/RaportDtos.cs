namespace BankZywnosci.DTOs;

public record FiltrRaportuPrzeplywuDto(
    string? Od,
    string? Do,
    string? Kategoria,
    string? TypOperacji);

public record PlikRaportuCsvDto(
    byte[] Zawartosc,
    string NazwaPliku);

