using BankZywnosci.DTOs;

namespace BankZywnosci.Services.Interfaces;

public interface IZapotrzebowanieService
{
    Task<List<ZapotrzebowanieDto>> PobierzDlaUzytkownikaAsync(string login, string rola, string nazwaOrganizacji);
    Task<ServiceResult<ZapotrzebowanieDto>> UtworzAsync(NoweZapotrzebowanieDto dto, string login, string nazwaOrganizacji);
    Task<ServiceResult<ZapotrzebowanieDto>> EdytujAsync(string id, EdycjaZapotrzebowaniaDto dto);
    Task<ServiceResult<ZapotrzebowanieDto>> AkceptujAsync(string id, AkceptacjaZapotrzebowaniaDto dto, string operatorNazwa);
    Task<ServiceResult<ZapotrzebowanieDto>> OdrzucAsync(string id, OdrzucenieZapotrzebowaniaDto dto);
    Task<ServiceResult<ZapotrzebowanieDto>> ZmienStanAsync(string id, ZmianaStanuDto dto, string login, string rola);
    Task<ServiceResult<ZapotrzebowanieDto>> AnulujAsync(string id, AnulowanieZapotrzebowaniaDto? dto, string login, string nazwaOrganizacji);
}
