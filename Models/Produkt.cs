using MongoDB.Bson;

namespace BankZywnosci.Models;

public class Produkt
{
    public ObjectId Id { get; set; }
    public string Nazwa { get; set; } = string.Empty;
    public int IloscNaStanie { get; set; }
}