using BankZywnosci.DTOs;

namespace BankZywnosci.Services.Interfaces;

public interface IRaportPrzeplywuService
{
    Task<ServiceResult<PlikRaportuCsvDto>> GenerujRaportCsvAsync(FiltrRaportuPrzeplywuDto filtr);
}

