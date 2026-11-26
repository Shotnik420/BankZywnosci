namespace BankZywnosci.DTOs;

public record LoginDto(string Login, string Haslo);
public record NoweZapotrzebowanieDto(string NazwaProduktu, int Ilosc);
public record ZmianaStanuDto(int StanRealizacji);