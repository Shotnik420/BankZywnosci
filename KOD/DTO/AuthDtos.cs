namespace BankZywnosci.DTOs;

public record LoginDto(string Login, string Haslo);

public record UserInfoDto(string Login, string Rola, string NazwaOrganizacji);

public record MagazynierDto(string Login, string Nazwa);
