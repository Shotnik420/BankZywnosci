namespace BankZywnosci.DTOs;

public record LoginDto(string Login, string Haslo);

public record RegisterDto(string NazwaOrganizacji, string Login, string Email, string Haslo);

public record RegisterResponseDto(string Login, string NazwaOrganizacji, string StatusKonta, string Message);

public record WniosekRejestracjiDto(
    string Login,
    string NazwaOrganizacji,
    string? Email,
    string StatusKonta,
    DateTime? DataRejestracji,
    DateTime? DataDecyzji,
    string? DecyzjaPrzez,
    string? PowodOdrzucenia);

public record OdrzucenieWnioskuDto(string? Powod);

public record PasswordResetRequestDto(string LoginLubEmail);

public record PasswordResetRequestResponseDto(string Message, string? DevResetToken = null);

public record PasswordResetConfirmDto(string Token, string NoweHaslo);

public record UserInfoDto(string Login, string Rola, string NazwaOrganizacji);

public record MagazynierDto(string Login, string Nazwa);

public record KontoUzytkownikaDto(string Login, string NazwaOrganizacji, string Rola);

public record EdycjaKontaDto(
    string Login,
    string NazwaOrganizacji,
    string Rola,
    string? Haslo);
