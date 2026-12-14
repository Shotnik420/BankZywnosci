using MongoDB.Bson;

namespace BankZywnosci.Models;

public class Powiadomienie
{
    public ObjectId Id { get; set; }
    public string OdbiorcaOrganizacja { get; set; } = string.Empty;
    public string? OdbiorcaLogin { get; set; }
    public string ZapotrzebowanieId { get; set; } = string.Empty;
    public string Typ { get; set; } = string.Empty; // "Edycja" | "ZmianaStatusu"
    public string Tresc { get; set; } = string.Empty;
    public bool Przeczytane { get; set; }
    public DateTime DataUtworzenia { get; set; }
}
