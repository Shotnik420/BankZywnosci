using BankZywnosci.DTOs;
using BankZywnosci.Models;

namespace BankZywnosci.Services.Interfaces;

public interface IPowiadomienieService
{
    Task<List<PowiadomienieDto>> PobierzDlaOrganizacjiAsync(string nazwaOrganizacji);
    Task WyslijPowiadomienieOEdycjiAsync(Zapotrzebowanie zapotrzebowanie, string opisZmiany);
    Task WyslijPowiadomienieOZmianieStatusuAsync(Zapotrzebowanie zapotrzebowanie, string? dodatkowyOpis = null);
    Task<ServiceResult> OznaczJakoPrzeczytaneAsync(string id, string nazwaOrganizacji);
    Task OznaczWszystkieJakoPrzeczytaneAsync(string nazwaOrganizacji);
    Task<List<ProduktAlertDto>> PobierzAlertyWaznosciDlaKoordynatoraAsync(int dniWyprzedzenia = 7);
    Task<ServiceResult> PrzypiszUtylizacjeAsync(PrzypiszUtylizacjeRequest request);
    Task<ServiceResult> PotwierdzUtylizacjeAsync(string powiadomienieId, string nazwaOrganizacji);
}
