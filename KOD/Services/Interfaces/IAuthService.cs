using BankZywnosci.DTOs;

namespace BankZywnosci.Services.Interfaces;

public interface IAuthService
{
    Task<ServiceResult<UserInfoDto>> ZweryfikujUzytkownikaAsync(LoginDto dto);
    Task<ServiceResult<RegisterResponseDto>> ZarejestrujUzytkownikaAsync(RegisterDto dto);
    Task<List<WniosekRejestracjiDto>> PobierzWnioskiRejestracjiAsync();
    Task<ServiceResult<WniosekRejestracjiDto>> AkceptujWniosekRejestracjiAsync(string login, string koordynatorLogin);
    Task<ServiceResult<WniosekRejestracjiDto>> OdrzucWniosekRejestracjiAsync(string login, OdrzucenieWnioskuDto dto, string koordynatorLogin);
    Task<ServiceResult<PasswordResetRequestResponseDto>> PoprosOResetHaslaAsync(PasswordResetRequestDto dto, bool isDevelopment);
    Task<ServiceResult> ZatwierdzResetHaslaAsync(PasswordResetConfirmDto dto);
    Task<List<MagazynierDto>> PobierzMagazynierowAsync();
    Task<List<KontoUzytkownikaDto>> PobierzKontaAsync();
    Task<ServiceResult<KontoUzytkownikaDto>> EdytujKontoAsync(string login, EdycjaKontaDto dto);
    Task<ServiceResult<KontoUzytkownikaDto>> UtworzKontoOrganizacjiAsync();
    Task<ServiceResult> UsunKontoAsync(string login, string wykonujacyLogin);
}
