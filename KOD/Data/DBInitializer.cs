using BankZywnosci.Models;
using Microsoft.AspNetCore.Identity;

namespace BankZywnosci.Data;

public static class DbInitializer
{
    public static void Seed(BankDbContext db)
    {
        // 1. Kategorie asortymentu
        DodajKategorieJesliBrak(db, "Jedzenie", "Produkty spożywcze suche, pieczywo, konserwy, oleje i makarony");
        DodajKategorieJesliBrak(db, "Nabiał i napoje", "Mleko, jogurty, sery, woda i soki");
        DodajKategorieJesliBrak(db, "Higiena i chemia", "Środki czystości i higieny osobistej");
        DodajKategorieJesliBrak(db, "Artykuły dla dzieci", "Kaszki, mleko modyfikowane, pieluchy");

        // 2. Uzupełnienie kategorii i dat ważności dla istniejących produktów (kompatybilność wsteczna)
        var teraz = DateTime.UtcNow.Date;
        var istniejaceProdukty = db.Produkty.ToList();
        var przesuniecieDni = 14;
        foreach (var p in istniejaceProdukty)
        {
            if (string.IsNullOrWhiteSpace(p.Kategoria))
                p.Kategoria = "Jedzenie";

            if (p.DataWaznosci is null)
            {
                p.DataWaznosci = teraz.AddDays(przesuniecieDni);
                przesuniecieDni += 20;
            }
        }

        // 3. Zestaw produktów z różnymi datami ważności (do prezentacji algorytmu FEFO)
        DodajProduktJesliBrak(db, "Chleb tostowy 500g", "Jedzenie", 15, teraz.AddDays(4));
        DodajProduktJesliBrak(db, "Konserwa warzywna", "Jedzenie", 40, teraz.AddDays(18));
        DodajProduktJesliBrak(db, "Makaron pełnoziarnisty 500g", "Jedzenie", 50, teraz.AddDays(45));
        DodajProduktJesliBrak(db, "Olej rzepakowy 1L", "Jedzenie", 30, teraz.AddDays(90));
        DodajProduktJesliBrak(db, "Mąka pszenna 1kg", "Jedzenie", 60, teraz.AddDays(120));

        DodajProduktJesliBrak(db, "Jogurt naturalny 400g", "Nabiał i napoje", 20, teraz.AddDays(5));
        DodajProduktJesliBrak(db, "Mleko UHT 1L", "Nabiał i napoje", 45, teraz.AddDays(35));
        DodajProduktJesliBrak(db, "Woda mineralna 1.5L", "Nabiał i napoje", 80, teraz.AddDays(180));

        DodajProduktJesliBrak(db, "Mydło w płynie 500ml", "Higiena i chemia", 25, teraz.AddDays(240));
        DodajProduktJesliBrak(db, "Płyn do naczyń 500ml", "Higiena i chemia", 30, teraz.AddDays(300));

        DodajProduktJesliBrak(db, "Kaszka mleczno-ryżowa", "Artykuły dla dzieci", 18, teraz.AddDays(12));
        DodajProduktJesliBrak(db, "Pieluchy rozmiar 4", "Artykuły dla dzieci", 35, null);

        // 4. Migracja starej roli "Admin" do "Koordynator"
        var legacyAdmin = db.Uzytkownicy.FirstOrDefault(u => u.Login == "admin" && u.Rola == "Admin");
        if (legacyAdmin is not null)
        {
            legacyAdmin.Rola = RoleUzytkownika.Koordynator;
        }

        // 5. Konta użytkowników zgodne z diagramem UML
        var hasher = new PasswordHasher<User>();
        DodajUzytkownikaJesliBrak(db, hasher, "koordynator", "koord123", RoleUzytkownika.Koordynator, "Bank Żywności - Koordynator", "koordynator@bankzywnosci.pl");
        DodajUzytkownikaJesliBrak(db, hasher, "magazynier", "magazyn123", RoleUzytkownika.Magazynier, "Jan Kowalski (Magazyn Główny)", "magazynier@bankzywnosci.pl");
        DodajUzytkownikaJesliBrak(db, hasher, "magazynier2", "magazyn123", RoleUzytkownika.Magazynier, "Anna Nowak (Magazyn Północ)", "magazynier2@bankzywnosci.pl");
        DodajUzytkownikaJesliBrak(db, hasher, "caritas", "caritas123", RoleUzytkownika.Organizacja, "Caritas Oddział Miejski", "caritas@bankzywnosci.pl");

        db.SaveChanges();

        // 6. Przykładowa historia ruchów magazynowych (tylko jeśli kolekcja jest pusta)
        RuchyMagazynoweSeed.SeedJesliPusta(db);
    }

    private static void DodajKategorieJesliBrak(BankDbContext db, string nazwa, string opis)
    {
        if (db.Kategorie.Any(k => k.Nazwa == nazwa)) return;
        db.Kategorie.Add(new Kategoria { Nazwa = nazwa, Opis = opis });
    }

    private static void DodajProduktJesliBrak(
        BankDbContext db,
        string nazwa,
        string kategoria,
        int ilosc,
        DateTime? dataWaznosci)
    {
        if (db.Produkty.Any(p => p.Nazwa == nazwa)) return;
        db.Produkty.Add(new Produkt
        {
            Nazwa = nazwa,
            Kategoria = kategoria,
            IloscNaStanie = ilosc,
            DataWaznosci = dataWaznosci
        });
    }

    private static void DodajUzytkownikaJesliBrak(
        BankDbContext db,
        PasswordHasher<User> hasher,
        string login,
        string haslo,
        string rola,
        string nazwaOrganizacji,
        string email)
    {
        var istniejacy = db.Uzytkownicy.FirstOrDefault(u => u.Login == login);
        if (istniejacy is not null)
        {
            if (string.IsNullOrWhiteSpace(istniejacy.Email))
                istniejacy.Email = email;
            if (string.IsNullOrWhiteSpace(istniejacy.StatusKonta))
                istniejacy.StatusKonta = StatusKonta.Aktywne;
            return;
        }

        var user = new User
        {
            Login = login,
            Email = email,
            Rola = rola,
            NazwaOrganizacji = nazwaOrganizacji,
            StatusKonta = StatusKonta.Aktywne
        };
        user.HasloHash = hasher.HashPassword(user, haslo);
        db.Uzytkownicy.Add(user);
    }
}
