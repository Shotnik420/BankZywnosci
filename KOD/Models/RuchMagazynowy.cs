using MongoDB.Bson;

namespace BankZywnosci.Models;

public static class TypRuchuMagazynowego
{
    public const string Przyjecie = "Przyjęcie";
    public const string Wydanie = "Wydanie";
}

public class RuchMagazynowy
{
    public ObjectId Id { get; set; }
    public DateTime DataOperacji { get; set; }
    public string TypOperacji { get; set; } = string.Empty;
    public string Kategoria { get; set; } = string.Empty;
    public string ProduktId { get; set; } = string.Empty;
    public string NazwaProduktu { get; set; } = string.Empty;
    public int Ilosc { get; set; }
    public DateTime? DataWaznosci { get; set; }
    public string? Odbiorca { get; set; }
    public string Operator { get; set; } = string.Empty;
    public string? ZapotrzebowanieId { get; set; }
}

