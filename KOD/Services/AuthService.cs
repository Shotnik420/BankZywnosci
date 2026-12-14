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
}
