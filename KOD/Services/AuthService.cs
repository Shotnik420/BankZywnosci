using BankZywnosci.DTOs;
using BankZywnosci.Models;
using BankZywnosci.Repositories.Interfaces;
using BankZywnosci.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace BankZywnosci.Services;

public class AuthService(IUserRepository userRepository) : IAuthService
{
    public async Task<UserInfoDto?> ZweryfikujUzytkownikaAsync(LoginDto dto)
    {
        var user = await userRepository.PobierzPoLoginieAsync(dto.Login);
        if (user is null) return null;

        var hasher = new PasswordHasher<User>();
        var wynik = hasher.VerifyHashedPassword(user, user.HasloHash, dto.Haslo);
        if (wynik == PasswordVerificationResult.Failed) return null;

        return new UserInfoDto(user.Login, user.Rola, user.NazwaOrganizacji);
    }

    public async Task<List<MagazynierDto>> PobierzMagazynierowAsync()
    {
        var magazynierzy = await userRepository.PobierzPoRoliAsync(RoleUzytkownika.Magazynier);
        return magazynierzy
            .Select(m => new MagazynierDto(m.Login, m.NazwaOrganizacji))
            .ToList();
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

    private static KontoUzytkownikaDto MapujKonto(User konto) =>
        new(konto.Login, konto.NazwaOrganizacji, konto.Rola);
}
