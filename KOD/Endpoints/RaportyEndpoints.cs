using BankZywnosci.DTOs;
using BankZywnosci.Models;
using BankZywnosci.Services;
using BankZywnosci.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BankZywnosci.Endpoints;

public static class RaportyEndpoints
{
    public static void MapRaportyEndpoints(this WebApplication app)
    {
        // Eksport raportu przepływu towarów do CSV (wyłącznie Koordynator)
        app.MapGet("/api/raporty/przeplyw-towarow/csv", async (
            [FromQuery(Name = "od")] string? dataOd,
            [FromQuery(Name = "do")] string? dataDo,
            [FromQuery(Name = "kategoria")] string? kategoria,
            [FromQuery(Name = "typOperacji")] string? typOperacji,
            IRaportPrzeplywuService raportService) =>
        {
            var filtr = new FiltrRaportuPrzeplywuDto(dataOd, dataDo, kategoria, typOperacji);
            var wynik = await raportService.GenerujRaportCsvAsync(filtr);

            if (!wynik.Success)
            {
                return wynik.ErrorType switch
                {
                    ServiceErrorType.BadRequest => Results.BadRequest(new { error = wynik.ErrorMessage }),
                    ServiceErrorType.Forbidden => Results.StatusCode(StatusCodes.Status403Forbidden),
                    _ => Results.Problem(wynik.ErrorMessage)
                };
            }

            return Results.File(
                wynik.Value!.Zawartosc,
                "text/csv; charset=utf-8",
                wynik.Value.NazwaPliku);
        }).RequireAuthorization(p => p.RequireRole(RoleUzytkownika.Koordynator));
    }
}

