using MongoDB.Bson;

namespace BankZywnosci.Models;

public class Produkt
{
    public ObjectId Id { get; set; }
    public string Nazwa { get; set; } = string.Empty;
    public string? Kategoria { get; set; }
    public int IloscNaStanie { get; set; }
    public DateTime? DataWaznosci { get; set; }
}
