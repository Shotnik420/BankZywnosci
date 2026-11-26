using BankZywnosci.Models;
using Microsoft.AspNetCore.Identity;

namespace BankZywnosci.Data;

public static class DbInitializer
{
    public static void Seed(BankDbContext db)
    {
        if (!db.Produkty.Any())
        {
            db.Produkty.AddRange(
                new Produkt { Nazwa = "Makaron pełnoziarnisty 500g", IloscNaStanie = 50 },
                new Produkt { Nazwa = "Olej rzepakowy 1L", IloscNaStanie = 30 },
                new Produkt { Nazwa = "Konserwa warzywna", IloscNaStanie = 40 }
            );
        }

        if (!db.Uzytkownicy.Any())
        {
            var hasher = new PasswordHasher<User>();

            var admin = new User
            {
                Login = "admin",
                Rola = "Admin",
                NazwaOrganizacji = "Bank Żywności – Centrala"
            };
            admin.HasloHash = hasher.HashPassword(admin, "admin123");

            var org = new User
            {
                Login = "caritas",
                Rola = "Organizacja",
                NazwaOrganizacji = "Caritas Oddział Miejski"
            };
            org.HasloHash = hasher.HashPassword(org, "caritas123");

            db.Uzytkownicy.AddRange(admin, org);
        }

        db.SaveChanges();
    }
}