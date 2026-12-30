using MongoDB.Bson;

namespace BankZywnosci.Models;

public class PasswordResetToken
{
    public ObjectId Id { get; set; }
    public string UserLogin { get; set; } = string.Empty;
    public string TokenHash { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public bool Used { get; set; }
    public DateTime CreatedAt { get; set; }
}

