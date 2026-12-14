using MongoDB.Bson;

namespace BankZywnosci.Models;

public class PozycjaZapotrzebowania
{
    public string ProduktId { get; set; } = string.Empty;
    public string NazwaProduktu { get; set; } = string.Empty;
    public int Ilosc { get; set; }
    public DateTime? DataWaznosci { get; set; }
}

public class Zapotrzebowanie
{
    public ObjectId Id { get; set; }
    public string Odbiorca { get; set; } = string.Empty;
    public string? OdbiorcaLogin { get; set; }
    public string? Kategoria { get; set; }
    public string NazwaProduktu { get; set; } = string.Empty;
    public int Ilosc { get; set; }
    public int StanRealizacji { get; set; }
    public List<PozycjaZapotrzebowania> DobraneProdukty { get; set; } = [];
    public int? LacznieDobrano { get; set; }
    public string? PodsumowanieDoboru { get; set; }
    public string? PrzypisanyMagazynier { get; set; }
    public string? PrzypisanyMagazynierNazwa { get; set; }
    public string? KomentarzKoordynatora { get; set; }
    public DateTime DataUtworzenia { get; set; }
    public DateTime? DataAktualizacji { get; set; }
}
