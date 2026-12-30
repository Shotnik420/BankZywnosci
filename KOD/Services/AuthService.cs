using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using BankZywnosci.DTOs;
using BankZywnosci.Models;
using BankZywnosci.Repositories.Interfaces;
using BankZywnosci.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace BankZywnosci.Services;

public class AuthService(
    IUserRepository userRepository,
    IPasswordResetTokenRepository passwordResetTokenRepository,
    ILogger<AuthService> logger) : IAuthService
{
    private static readonly TimeSpan CzasWaznosciTokenu = TimeSpan.FromMinutes(30);
    private static readonly Regex DozwolonyLoginRegex = new("^[a-zA-Z0-9._-]+$", RegexOptions.Compiled);

    public async Task<ServiceResult<UserInfoDto>> ZweryfikujUzytkownikaAsync(LoginDto dto)
    {
        var login = dto.Login?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(dto.Haslo))
            return ServiceResult<UserInfoDto>.Fail(ServiceErrorType.BadRequest, "Błędny login lub hasło.");

        var user = await userRepository.PobierzPoLoginieAsync(login);
        if (user is null)
            return ServiceResult<UserInfoDto>.Fail(ServiceErrorType.BadRequest, "Błędny login lub hasło.");

        var hasher = new PasswordHasher<User>();
        var wynik = hasher.VerifyHashedPassword(user, user.HasloHash, dto.Haslo);
        if (wynik == PasswordVerificationResult.Failed)
            return ServiceResult<UserInfoDto>.Fail(ServiceErrorType.BadRequest, "Błędny login lub hasło.");

        var status = NormalizujStatus(user.StatusKonta);
        if (status == StatusKonta.Oczekujace)
        {
            return ServiceResult<UserInfoDto>.Fail(
                ServiceErrorType.Forbidden,
                "Twoje konto oczekuje na akceptację przez koordynatora. Będziesz mógł się zalogować po jego zatwierdzeniu.");
        }

        if (status == StatusKonta.Odrzucone)
        {
            var komunikat = string.IsNullOrWhiteSpace(user.PowodOdrzucenia)
                ? "Wniosek o utworzenie konta został odrzucony przez koordynatora."
                : $"Wniosek o utworzenie konta został odrzucony przez koordynatora. Powód: {user.PowodOdrzucenia}";
            return ServiceResult<UserInfoDto>.Fail(ServiceErrorType.Forbidden, komunikat);
        }

        return ServiceResult<UserInfoDto>.Ok(new UserInfoDto(user.Login, user.Rola, user.NazwaOrganizacji));
    }

    public async Task<ServiceResult<RegisterResponseDto>> ZarejestrujUzytkownikaAsync(RegisterDto dto)
    {
        var nazwaOrganizacji = dto.NazwaOrganizacji?.Trim() ?? string.Empty;
        var login = dto.Login?.Trim() ?? string.Empty;
        var email = dto.Email?.Trim().ToLowerInvariant() ?? string.Empty;
        var haslo = dto.Haslo ?? string.Empty;

        if (string.IsNullOrWhiteSpace(nazwaOrganizacji))
            return ServiceResult<RegisterResponseDto>.Fail(ServiceErrorType.BadRequest, "Nazwa organizacji jest wymagana.");

        if (login.Length < 3)
            return ServiceResult<RegisterResponseDto>.Fail(ServiceErrorType.BadRequest, "Login musi mieć co najmniej 3 znaki.");

        if (!DozwolonyLoginRegex.IsMatch(login))
            return ServiceResult<RegisterResponseDto>.Fail(
                ServiceErrorType.BadRequest,
                "Login może zawierać tylko litery, cyfry, kropki, myślniki i podkreślenia.");

        if (!CzyPoprawnyEmail(email))
            return ServiceResult<RegisterResponseDto>.Fail(ServiceErrorType.BadRequest, "Podaj poprawny adres e-mail.");

        if (haslo.Length < 6)
            return ServiceResult<RegisterResponseDto>.Fail(ServiceErrorType.BadRequest, "Hasło musi mieć co najmniej 6 znaków.");

        var istniejacyPoLoginie = await userRepository.PobierzPoLoginieAsync(login);
        if (istniejacyPoLoginie is not null)
            return ServiceResult<RegisterResponseDto>.Fail(ServiceErrorType.Conflict, "Użytkownik o takim loginie już istnieje.");

        var istniejacyPoEmailu = await userRepository.PobierzPoEmailuAsync(email);
        if (istniejacyPoEmailu is not null)
            return ServiceResult<RegisterResponseDto>.Fail(ServiceErrorType.Conflict, "Konto z takim adresem e-mail już istnieje.");

        var user = new User
        {
            Login = login,
            Email = email,
            Rola = RoleUzytkownika.Organizacja,
            NazwaOrganizacji = nazwaOrganizacji,
            StatusKonta = StatusKonta.Oczekujace,
            DataRejestracji = DateTime.UtcNow
        };

        var hasher = new PasswordHasher<User>();
        user.HasloHash = hasher.HashPassword(user, haslo);

        await userRepository.DodajAsync(user);

        logger.LogInformation(
            "Złożono wniosek o utworzenie konta organizacji (oczekuje na akceptację): {Login} ({NazwaOrganizacji})",
            user.Login,
            user.NazwaOrganizacji);

        return ServiceResult<RegisterResponseDto>.Ok(new RegisterResponseDto(
            user.Login,
            user.NazwaOrganizacji,
            user.StatusKonta,
            $"Wniosek o utworzenie konta dla organizacji {user.NazwaOrganizacji} (login: {user.Login}) został wysłany i oczekuje na akceptację koordynatora. Dopiero po jego zatwierdzeniu będzie można się zalogować."));
    }

    public async Task<List<WniosekRejestracjiDto>> PobierzWnioskiRejestracjiAsync()
    {
        var organizacje = await userRepository.PobierzPoRoliAsync(RoleUzytkownika.Organizacja);

        return organizacje
            .OrderBy(u => KolejnoscStatusu(NormalizujStatus(u.StatusKonta)))
            .ThenByDescending(u => u.DataRejestracji ?? DateTime.MinValue)
            .Select(MapujWniosek)
            .ToList();
    }

    public async Task<ServiceResult<WniosekRejestracjiDto>> AkceptujWniosekRejestracjiAsync(
        string login,
        string koordynatorLogin)
    {
        var user = await userRepository.PobierzPoLoginieAsync(login.Trim());
        if (user is null || user.Rola != RoleUzytkownika.Organizacja)
            return ServiceResult<WniosekRejestracjiDto>.Fail(ServiceErrorType.NotFound, "Nie znaleziono wniosku dla podanego loginu.");

        user.StatusKonta = StatusKonta.Aktywne;
        user.DataDecyzji = DateTime.UtcNow;
        user.DecyzjaPrzez = koordynatorLogin;
        user.PowodOdrzucenia = null;

        await userRepository.ZapiszZmianyAsync();

        logger.LogInformation(
            "Koordynator {Koordynator} zaakceptował konto organizacji {Login} ({NazwaOrganizacji}).",
            koordynatorLogin,
            user.Login,
            user.NazwaOrganizacji);

        return ServiceResult<WniosekRejestracjiDto>.Ok(MapujWniosek(user));
    }

    public async Task<ServiceResult<WniosekRejestracjiDto>> OdrzucWniosekRejestracjiAsync(
        string login,
        OdrzucenieWnioskuDto dto,
        string koordynatorLogin)
    {
        var user = await userRepository.PobierzPoLoginieAsync(login.Trim());
        if (user is null || user.Rola != RoleUzytkownika.Organizacja)
            return ServiceResult<WniosekRejestracjiDto>.Fail(ServiceErrorType.NotFound, "Nie znaleziono wniosku dla podanego loginu.");

        user.StatusKonta = StatusKonta.Odrzucone;
        user.DataDecyzji = DateTime.UtcNow;
        user.DecyzjaPrzez = koordynatorLogin;
        user.PowodOdrzucenia = string.IsNullOrWhiteSpace(dto.Powod) ? null : dto.Powod.Trim();

        await userRepository.ZapiszZmianyAsync();

        logger.LogInformation(
            "Koordynator {Koordynator} odrzucił wniosek organizacji {Login} ({NazwaOrganizacji}).",
            koordynatorLogin,
            user.Login,
            user.NazwaOrganizacji);

        return ServiceResult<WniosekRejestracjiDto>.Ok(MapujWniosek(user));
    }

    public async Task<ServiceResult<PasswordResetRequestResponseDto>> PoprosOResetHaslaAsync(
        PasswordResetRequestDto dto,
        bool isDevelopment)
    {
        var loginLubEmail = dto.LoginLubEmail?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(loginLubEmail))
        {
            return ServiceResult<PasswordResetRequestResponseDto>.Fail(
                ServiceErrorType.BadRequest,
                "Podaj login lub adres e-mail.");
        }

        const string standardowyKomunikat =
            "Jeśli konto istnieje w systemie, wygenerowano kod resetowania hasła.";

        var user = await userRepository.PobierzPoLoginieAsync(loginLubEmail)
            ?? await userRepository.PobierzPoEmailuAsync(loginLubEmail.ToLowerInvariant());

        if (user is null || NormalizujStatus(user.StatusKonta) != StatusKonta.Aktywne)
            return ServiceResult<PasswordResetRequestResponseDto>.Ok(new PasswordResetRequestResponseDto(standardowyKomunikat));

        // Unieważnij poprzednie niewykorzystane tokeny tego użytkownika
        var aktywne = await passwordResetTokenRepository.PobierzAktywneDlaUzytkownikaAsync(user.Login);
        foreach (var stary in aktywne)
        {
            stary.Used = true;
        }
        if (aktywne.Count > 0)
        {
            await passwordResetTokenRepository.ZapiszZmianyAsync();
        }

        var surowyToken = WygenerujToken();
        var hashTokenu = ObliczSha256(surowyToken);
        var teraz = DateTime.UtcNow;

        var encjaTokenu = new PasswordResetToken
        {
            UserLogin = user.Login,
            TokenHash = hashTokenu,
            CreatedAt = teraz,
            ExpiresAt = teraz.Add(CzasWaznosciTokenu),
            Used = false
        };

        await passwordResetTokenRepository.DodajAsync(encjaTokenu);

        logger.LogInformation(
            "Wygenerowano token resetu hasła dla użytkownika {Login} (ważny do {ExpiresAt:O}): {Token}",
            user.Login,
            encjaTokenu.ExpiresAt,
            surowyToken);

        var komunikat = isDevelopment
            ? "Wygenerowano jednorazowy kod resetowania hasła (tryb developerski — bez wysyłki SMTP). Wprowadź go poniżej, aby ustawić nowe hasło."
            : standardowyKomunikat;

        return ServiceResult<PasswordResetRequestResponseDto>.Ok(
            new PasswordResetRequestResponseDto(komunikat, isDevelopment ? surowyToken : null));
    }

    public async Task<ServiceResult> ZatwierdzResetHaslaAsync(PasswordResetConfirmDto dto)
    {
        var token = dto.Token?.Trim() ?? string.Empty;
        var noweHaslo = dto.NoweHaslo ?? string.Empty;

        if (string.IsNullOrWhiteSpace(token))
            return ServiceResult.Fail(ServiceErrorType.BadRequest, "Podaj kod resetowania hasła.");

        if (noweHaslo.Length < 6)
            return ServiceResult.Fail(ServiceErrorType.BadRequest, "Nowe hasło musi mieć co najmniej 6 znaków.");

        var hashTokenu = ObliczSha256(token);
        var encjaTokenu = await passwordResetTokenRepository.PobierzAktywnyPoHashuAsync(hashTokenu);

        if (encjaTokenu is null || encjaTokenu.ExpiresAt <= DateTime.UtcNow)
            return ServiceResult.Fail(ServiceErrorType.BadRequest, "Kod resetowania hasła jest nieprawidłowy lub wygasł.");

        var user = await userRepository.PobierzPoLoginieAsync(encjaTokenu.UserLogin);
        if (user is null || NormalizujStatus(user.StatusKonta) != StatusKonta.Aktywne)
            return ServiceResult.Fail(ServiceErrorType.BadRequest, "Nie znaleziono aktywnego konta użytkownika.");

        var hasher = new PasswordHasher<User>();
        user.HasloHash = hasher.HashPassword(user, noweHaslo);
        await userRepository.ZapiszZmianyAsync();

        encjaTokenu.Used = true;
        await passwordResetTokenRepository.ZapiszZmianyAsync();

        logger.LogInformation("Zresetowano hasło dla użytkownika {Login}.", user.Login);

        return ServiceResult.Ok();
    }

    public async Task<List<MagazynierDto>> PobierzMagazynierowAsync()
    {
        var magazynierzy = await userRepository.PobierzPoRoliAsync(RoleUzytkownika.Magazynier);
        return magazynierzy
            .Select(m => new MagazynierDto(m.Login, m.NazwaOrganizacji))
            .ToList();
    }

    private static string NormalizujStatus(string? status) =>
        string.IsNullOrWhiteSpace(status) ? StatusKonta.Aktywne : status;

    private static int KolejnoscStatusu(string status) => status switch
    {
        StatusKonta.Oczekujace => 0,
        StatusKonta.Odrzucone => 1,
        _ => 2
    };

    private static WniosekRejestracjiDto MapujWniosek(User u) =>
        new(
            u.Login,
            u.NazwaOrganizacji,
            u.Email,
            NormalizujStatus(u.StatusKonta),
            u.DataRejestracji,
            u.DataDecyzji,
            u.DecyzjaPrzez,
            u.PowodOdrzucenia);

    private static bool CzyPoprawnyEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) return false;
        return MailAddress.TryCreate(email, out var addr) &&
               string.Equals(addr.Address, email, StringComparison.OrdinalIgnoreCase);
    }

    private static string WygenerujToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(24);
        return Convert.ToBase64String(bytes)
            .Replace("+", "-")
            .Replace("/", "_")
            .TrimEnd('=');
    }

    private static string ObliczSha256(string input)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
    public async Task<List<KontoUzytkownikaDto>> PobierzKontaAsync()
    {
        var konta = await userRepository.PobierzWszystkichAsync();
        return konta
            .Select(MapujKonto)
            .ToList();
    }

    public async Task<ServiceResult<KontoUzytkownikaDto>> EdytujKontoAsync(
        string login,
        EdycjaKontaDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Login) ||
            string.IsNullOrWhiteSpace(dto.NazwaOrganizacji))
        {
            return ServiceResult<KontoUzytkownikaDto>.Fail(
                ServiceErrorType.BadRequest,
                "Login i nazwa są wymagane.");
        }

        var nowyLogin = dto.Login.Trim();
        var nowaNazwa = dto.NazwaOrganizacji.Trim();
        if (string.IsNullOrWhiteSpace(login))
        {
            return ServiceResult<KontoUzytkownikaDto>.Fail(
                ServiceErrorType.BadRequest,
                "Nieprawidłowy login konta.");
        }

        if (dto.Rola is not RoleUzytkownika.Koordynator
            and not RoleUzytkownika.Magazynier
            and not RoleUzytkownika.Organizacja)
        {
            return ServiceResult<KontoUzytkownikaDto>.Fail(
                ServiceErrorType.BadRequest,
                "Nieprawidłowa rola użytkownika.");
        }

        if (!string.IsNullOrEmpty(dto.Haslo) &&
            (string.IsNullOrWhiteSpace(dto.Haslo) || dto.Haslo.Length < 8))
        {
            return ServiceResult<KontoUzytkownikaDto>.Fail(
                ServiceErrorType.BadRequest,
                "Nowe hasło musi mieć co najmniej 8 znaków i nie może składać się z samych spacji.");
        }

        var konto = await userRepository.PobierzPoLoginieAsync(login);
        if (konto is null)
        {
            return ServiceResult<KontoUzytkownikaDto>.Fail(
                ServiceErrorType.NotFound,
                "Nie znaleziono konta.");
        }

        if (konto.Rola == RoleUzytkownika.Koordynator &&
            dto.Rola != RoleUzytkownika.Koordynator)
        {
            var liczbaKoordynatorow = (await userRepository.PobierzWszystkichAsync())
                .Count(user => user.Rola == RoleUzytkownika.Koordynator);
            if (liczbaKoordynatorow <= 1)
            {
                return ServiceResult<KontoUzytkownikaDto>.Fail(
                    ServiceErrorType.BadRequest,
                    "Nie można zmienić roli ostatniego konta koordynatora.");
            }
        }

        if (nowyLogin != konto.Login &&
            await userRepository.PobierzPoLoginieAsync(nowyLogin) is not null)
        {
            return ServiceResult<KontoUzytkownikaDto>.Fail(
                ServiceErrorType.BadRequest,
                "Podany login jest już zajęty.");
        }

        konto.Login = nowyLogin;
        konto.NazwaOrganizacji = nowaNazwa;
        konto.Rola = dto.Rola;

        if (!string.IsNullOrEmpty(dto.Haslo))
        {
            konto.HasloHash = new PasswordHasher<User>().HashPassword(konto, dto.Haslo);
        }

        await userRepository.ZapiszZmianyAsync();
        return ServiceResult<KontoUzytkownikaDto>.Ok(MapujKonto(konto));
    }

    public async Task<ServiceResult<KontoUzytkownikaDto>> UtworzKontoOrganizacjiAsync()
    {
        const string login = "test";
        if (await userRepository.PobierzPoLoginieAsync(login) is not null)
        {
            return ServiceResult<KontoUzytkownikaDto>.Fail(
                ServiceErrorType.BadRequest,
                "Konto z loginem „test” już istnieje. Nie zostało zmienione.");
        }

        var konto = new User
        {
            Login = login,
            NazwaOrganizacji = "PLACEHOLDER",
            Rola = RoleUzytkownika.Organizacja
        };
        konto.HasloHash = new PasswordHasher<User>().HashPassword(konto, login);

        await userRepository.DodajAsync(konto);
        return ServiceResult<KontoUzytkownikaDto>.Ok(MapujKonto(konto));
    }

    public async Task<ServiceResult> UsunKontoAsync(string login, string wykonujacyLogin)
    {
        if (string.IsNullOrWhiteSpace(login))
        {
            return ServiceResult.Fail(ServiceErrorType.BadRequest, "Nieprawidłowy login konta.");
        }

        if (string.Equals(login, wykonujacyLogin, StringComparison.Ordinal))
        {
            return ServiceResult.Fail(
                ServiceErrorType.BadRequest,
                "Nie można usunąć konta, na którym jesteś zalogowany.");
        }

        var konto = await userRepository.PobierzPoLoginieAsync(login);
        if (konto is null)
        {
            return ServiceResult.Fail(ServiceErrorType.NotFound, "Nie znaleziono konta.");
        }

        if (konto.Rola == RoleUzytkownika.Koordynator)
        {
            var liczbaKoordynatorow = (await userRepository.PobierzWszystkichAsync())
                .Count(user => user.Rola == RoleUzytkownika.Koordynator);
            if (liczbaKoordynatorow <= 1)
            {
                return ServiceResult.Fail(
                    ServiceErrorType.BadRequest,
                    "Nie można usunąć ostatniego konta koordynatora.");
            }
        }

        await userRepository.UsunAsync(konto);
        return ServiceResult.Ok();
    }

    private static KontoUzytkownikaDto MapujKonto(User konto) =>
        new(konto.Login, konto.NazwaOrganizacji, konto.Rola);
}
