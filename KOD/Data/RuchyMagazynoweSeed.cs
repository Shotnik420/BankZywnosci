using BankZywnosci.Models;

namespace BankZywnosci.Data;

public static class RuchyMagazynoweSeed
{
    public static void SeedJesliPusta(BankDbContext db)
    {
        if (db.RuchyMagazynowe.Any()) return;

        var dzisUtc = DateTime.UtcNow.Date;
        var produktyPoNazwie = db.Produkty
            .ToList()
            .GroupBy(p => p.Nazwa, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First().Id.ToString(), StringComparer.OrdinalIgnoreCase);

        string PobierzProduktId(string nazwa) =>
            produktyPoNazwie.TryGetValue(nazwa, out var id) ? id : string.Empty;

        var przykladoweRuchy = new List<RuchMagazynowy>
        {
            new()
            {
                DataOperacji = DateTime.SpecifyKind(dzisUtc.AddDays(-24).AddHours(9).AddMinutes(15), DateTimeKind.Utc),
                TypOperacji = TypRuchuMagazynowego.Przyjecie,
                Kategoria = "Jedzenie",
                ProduktId = PobierzProduktId("Makaron pełnoziarnisty 500g"),
                NazwaProduktu = "Makaron pełnoziarnisty 500g",
                Ilosc = 50,
                DataWaznosci = dzisUtc.AddDays(45),
                Odbiorca = null,
                Operator = "Jan Kowalski (Magazyn Główny)"
            },
            new()
            {
                DataOperacji = DateTime.SpecifyKind(dzisUtc.AddDays(-21).AddHours(11).AddMinutes(30), DateTimeKind.Utc),
                TypOperacji = TypRuchuMagazynowego.Przyjecie,
                Kategoria = "Nabiał i napoje",
                ProduktId = PobierzProduktId("Mleko UHT 1L"),
                NazwaProduktu = "Mleko UHT 1L",
                Ilosc = 45,
                DataWaznosci = dzisUtc.AddDays(35),
                Odbiorca = null,
                Operator = "Anna Nowak (Magazyn Północ)"
            },
            new()
            {
                DataOperacji = DateTime.SpecifyKind(dzisUtc.AddDays(-18).AddHours(13).AddMinutes(45), DateTimeKind.Utc),
                TypOperacji = TypRuchuMagazynowego.Wydanie,
                Kategoria = "Jedzenie",
                ProduktId = PobierzProduktId("Chleb tostowy 500g"),
                NazwaProduktu = "Chleb tostowy 500g",
                Ilosc = 12,
                DataWaznosci = dzisUtc.AddDays(4),
                Odbiorca = "Caritas Oddział Miejski",
                Operator = "Bank Żywności - Koordynator"
            },
            new()
            {
                DataOperacji = DateTime.SpecifyKind(dzisUtc.AddDays(-15).AddHours(8).AddMinutes(50), DateTimeKind.Utc),
                TypOperacji = TypRuchuMagazynowego.Przyjecie,
                Kategoria = "Higiena i chemia",
                ProduktId = PobierzProduktId("Mydło w płynie 500ml"),
                NazwaProduktu = "Mydło w płynie 500ml",
                Ilosc = 25,
                DataWaznosci = dzisUtc.AddDays(240),
                Odbiorca = null,
                Operator = "Jan Kowalski (Magazyn Główny)"
            },
            new()
            {
                DataOperacji = DateTime.SpecifyKind(dzisUtc.AddDays(-12).AddHours(14).AddMinutes(10), DateTimeKind.Utc),
                TypOperacji = TypRuchuMagazynowego.Wydanie,
                Kategoria = "Nabiał i napoje",
                ProduktId = PobierzProduktId("Jogurt naturalny 400g"),
                NazwaProduktu = "Jogurt naturalny 400g",
                Ilosc = 15,
                DataWaznosci = dzisUtc.AddDays(5),
                Odbiorca = "Caritas Oddział Miejski",
                Operator = "Bank Żywności - Koordynator"
            },
            new()
            {
                DataOperacji = DateTime.SpecifyKind(dzisUtc.AddDays(-9).AddHours(10).AddMinutes(20), DateTimeKind.Utc),
                TypOperacji = TypRuchuMagazynowego.Przyjecie,
                Kategoria = "Artykuły dla dzieci",
                ProduktId = PobierzProduktId("Pieluchy rozmiar 4"),
                NazwaProduktu = "Pieluchy rozmiar 4",
                Ilosc = 35,
                DataWaznosci = null,
                Odbiorca = null,
                Operator = "Anna Nowak (Magazyn Północ)"
            },
            new()
            {
                DataOperacji = DateTime.SpecifyKind(dzisUtc.AddDays(-6).AddHours(12).AddMinutes(5), DateTimeKind.Utc),
                TypOperacji = TypRuchuMagazynowego.Przyjecie,
                Kategoria = "Jedzenie",
                ProduktId = PobierzProduktId("Konserwa warzywna"),
                NazwaProduktu = "Konserwa warzywna",
                Ilosc = 40,
                DataWaznosci = dzisUtc.AddDays(18),
                Odbiorca = null,
                Operator = "Jan Kowalski (Magazyn Główny)"
            },
            new()
            {
                DataOperacji = DateTime.SpecifyKind(dzisUtc.AddDays(-3).AddHours(15).AddMinutes(40), DateTimeKind.Utc),
                TypOperacji = TypRuchuMagazynowego.Wydanie,
                Kategoria = "Artykuły dla dzieci",
                ProduktId = PobierzProduktId("Kaszka mleczno-ryżowa"),
                NazwaProduktu = "Kaszka mleczno-ryżowa",
                Ilosc = 10,
                DataWaznosci = dzisUtc.AddDays(12),
                Odbiorca = "Caritas Oddział Miejski",
                Operator = "Bank Żywności - Koordynator"
            },
            new()
            {
                DataOperacji = DateTime.SpecifyKind(dzisUtc.AddDays(-1).AddHours(10).AddMinutes(0), DateTimeKind.Utc),
                TypOperacji = TypRuchuMagazynowego.Wydanie,
                Kategoria = "Jedzenie",
                ProduktId = PobierzProduktId("Konserwa warzywna"),
                NazwaProduktu = "Konserwa warzywna",
                Ilosc = 18,
                DataWaznosci = dzisUtc.AddDays(18),
                Odbiorca = "Caritas Oddział Miejski",
                Operator = "Bank Żywności - Koordynator"
            }
        };

        db.RuchyMagazynowe.AddRange(przykladoweRuchy);
        db.SaveChanges();
    }
}

