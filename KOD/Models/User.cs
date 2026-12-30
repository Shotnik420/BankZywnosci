using MongoDB.Bson;

namespace BankZywnosci.Models;

public static class StatusKonta
{
    public const string Oczekujace = "Oczekujace";
    public const string Aktywne = "Aktywne";
    public const string Odrzucone = "Odrzucone";
}

public class User
{
    public ObjectId Id { get; set; }
    public string Login { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string HasloHash { get; set; } = string.Empty;
    public string Rola { get; set; } = string.Empty;
    public string NazwaOrganizacji { get; set; } = string.Empty;
    public string? StatusKonta { get; set; } = BankZywnosci.Models.StatusKonta.Aktywne;
    public DateTime? DataRejestracji { get; set; }
    public DateTime? DataDecyzji { get; set; }
    public string? DecyzjaPrzez { get; set; }
    public string? PowodOdrzucenia { get; set; }
}
