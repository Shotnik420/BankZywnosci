namespace BankZywnosci.DTOs;

public record LoginDto(string Login, string Haslo);

public record UserInfoDto(string Login, string Rola, string NazwaOrganizacji);

public record MagazynierDto(string Login, string Nazwa);

public record KontoUzytkownikaDto(string Login, string NazwaOrganizacji, string Rola);

public record EdycjaKontaDto(
    string Login,
    string NazwaOrganizacji,
    string Rola,
    string? Haslo);
