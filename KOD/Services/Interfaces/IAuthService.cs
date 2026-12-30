using BankZywnosci.DTOs;

namespace BankZywnosci.Services.Interfaces;

public interface IAuthService
{
    Task<UserInfoDto?> ZweryfikujUzytkownikaAsync(LoginDto dto);
    Task<List<MagazynierDto>> PobierzMagazynierowAsync();
    Task<List<KontoUzytkownikaDto>> PobierzKontaAsync();
    Task<ServiceResult<KontoUzytkownikaDto>> EdytujKontoAsync(string login, EdycjaKontaDto dto);
    Task<ServiceResult<KontoUzytkownikaDto>> UtworzKontoOrganizacjiAsync();
    Task<ServiceResult> UsunKontoAsync(string login, string wykonujacyLogin);
}
