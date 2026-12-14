using BankZywnosci.DTOs;

namespace BankZywnosci.Services.Interfaces;

public interface IAuthService
{
    Task<UserInfoDto?> ZweryfikujUzytkownikaAsync(LoginDto dto);
    Task<List<MagazynierDto>> PobierzMagazynierowAsync();
}
