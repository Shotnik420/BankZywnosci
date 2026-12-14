using MongoDB.Bson;

namespace BankZywnosci.Models;

public class User
{
    public ObjectId Id { get; set; }
    public string Login { get; set; } = string.Empty;
    public string HasloHash { get; set; } = string.Empty;
    public string Rola { get; set; } = string.Empty;
    public string NazwaOrganizacji { get; set; } = string.Empty;
}
