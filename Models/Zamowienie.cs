using MongoDB.Bson;

namespace BankZywnosci.Models;
public class Zapotrzebowanie
{
    public ObjectId Id { get; set; }
    public string Odbiorca { get; set; } = string.Empty;
    public string NazwaProduktu { get; set; } = string.Empty;
    public int Ilosc { get; set; }

    public int StanRealizacji { get; set; }    
    public DateTime DataUtworzenia { get; set; }
}