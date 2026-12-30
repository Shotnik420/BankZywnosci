namespace BankZywnosci.Models;

public static class RoleUzytkownika
{
    public const string Koordynator = "Koordynator";
    public const string Magazynier = "Magazynier";
    public const string Organizacja = "Organizacja";
}

public enum StatusRealizacji
{
    Zlozone = 0,
    Zaakceptowane = 1,
    DoOdbioru = 2,
    Odrzucone = 3,
    Zrealizowane = 4,
    Anulowane = 5
}
