using MongoDB.Bson;

namespace BankZywnosci.Models;

public class Kategoria
{
    public ObjectId Id { get; set; }
    public string Nazwa { get; set; } = string.Empty;
    public string Opis { get; set; } = string.Empty;
}
