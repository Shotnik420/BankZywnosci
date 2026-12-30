using BankZywnosci.DTOs;

namespace BankZywnosci.Services.Interfaces;

public interface IProduktService
{
    Task<List<ProduktDto>> PobierzWszystkieAsync();
    Task<List<KategoriaDto>> PobierzKategorieAsync();
    Task<ServiceResult<ProduktDto>> PrzyjmijDarAsync(PrzyjecieDaruDto dto, string operatorNazwa);
}
