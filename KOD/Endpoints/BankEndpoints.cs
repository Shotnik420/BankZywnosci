using System.Security.Claims;
using BankZywnosci.DTOs;
using BankZywnosci.Models;
using BankZywnosci.Services;
using BankZywnosci.Services.Interfaces;

namespace BankZywnosci.Endpoints;

public static class BankEndpoints
{
    public static void MapBankEndpoints(this WebApplication app)
    {
        app.MapGet("/api/produkty", async (IProduktService produktService) =>
            Results.Ok(await produktService.PobierzWszystkieAsync()))
            .RequireAuthorization();

        // Przyjęcie darów na stan magazynowy (Magazynier)
        app.MapPost("/api/produkty/przyjecie", async (
            PrzyjecieDaruDto dto,
            IProduktService produktService,
            ClaimsPrincipal user) =>
        {
            var wynik = await produktService.PrzyjmijDarAsync(dto, PobierzNazweOperatora(user));
            return wynik.Success
                ? Results.Created($"/api/produkty/{wynik.Value!.Id}", wynik.Value)
                : MapujBlad(wynik.ErrorType, wynik.ErrorMessage);
        }).RequireAuthorization(p => p.RequireRole(RoleUzytkownika.Magazynier));

        app.MapGet("/api/kategorie", async (IProduktService produktService) =>
            Results.Ok(await produktService.PobierzKategorieAsync()))
            .RequireAuthorization();

        // Podgląd propozycji doboru asortymentu (algorytm FEFO) dla kategorii i ilości
        app.MapPost("/api/zapotrzebowania/podglad-doboru", async (
            PodgladDoboruDto dto,
            IDoborAsortymentuService doborService) =>
        {
            if (string.IsNullOrWhiteSpace(dto.Kategoria) || dto.Ilosc <= 0)
                return Results.BadRequest(new { error = "Podaj poprawną kategorię oraz ilość większą od zera." });

            var wynik = await doborService.DobierzProduktyAsync(dto.Kategoria, dto.Ilosc);
            return Results.Ok(wynik);
        }).RequireAuthorization();

        // Wgląd do zapotrzebowań (zależny od roli: Koordynator / Magazynier / Organizacja)
        app.MapGet("/api/zapotrzebowania", async (IZapotrzebowanieService service, ClaimsPrincipal user) =>
        {
            var login = user.Identity?.Name ?? string.Empty;
            var rola = user.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
            var nazwaOrg = user.FindFirstValue("NazwaOrganizacji") ?? string.Empty;

            var lista = await service.PobierzDlaUzytkownikaAsync(login, rola, nazwaOrg);
            return Results.Ok(lista);
        }).RequireAuthorization();

        // Złożenie nowego zapotrzebowania przez przedstawiciela organizacji
        app.MapPost("/api/zapotrzebowania", async (
            NoweZapotrzebowanieDto dto,
            IZapotrzebowanieService service,
            ClaimsPrincipal user) =>
        {
            var login = user.Identity?.Name ?? string.Empty;
            var nazwaOrg = user.FindFirstValue("NazwaOrganizacji") ?? "Nieznana organizacja";

            var wynik = await service.UtworzAsync(dto, login, nazwaOrg);
            return wynik.Success
                ? Results.Created($"/api/zapotrzebowania/{wynik.Value!.Id}", wynik.Value)
                : MapujBlad(wynik.ErrorType, wynik.ErrorMessage);
        }).RequireAuthorization(p => p.RequireRole(RoleUzytkownika.Organizacja));

        // Edycja zapotrzebowania przez Koordynatora (+ powiadomienie przedstawiciela)
        app.MapPut("/api/zapotrzebowania/{id}", async (
            string id,
            EdycjaZapotrzebowaniaDto dto,
            IZapotrzebowanieService service) =>
        {
            var wynik = await service.EdytujAsync(id, dto);
            return wynik.Success
                ? Results.Ok(wynik.Value)
                : MapujBlad(wynik.ErrorType, wynik.ErrorMessage);
        }).RequireAuthorization(p => p.RequireRole(RoleUzytkownika.Koordynator));

        // Akceptacja zapotrzebowania (+ przypisanie magazyniera + zmiana statusu + powiadomienie)
        app.MapPost("/api/zapotrzebowania/{id}/akceptuj", async (
            string id,
            AkceptacjaZapotrzebowaniaDto dto,
            IZapotrzebowanieService service,
            ClaimsPrincipal user) =>
        {
            var wynik = await service.AkceptujAsync(id, dto, PobierzNazweOperatora(user));
            return wynik.Success
                ? Results.Ok(wynik.Value)
                : MapujBlad(wynik.ErrorType, wynik.ErrorMessage);
        }).RequireAuthorization(p => p.RequireRole(RoleUzytkownika.Koordynator));

        // Odrzucenie zapotrzebowania (+ zmiana statusu + powiadomienie)
        app.MapPost("/api/zapotrzebowania/{id}/odrzuc", async (
            string id,
            OdrzucenieZapotrzebowaniaDto dto,
            IZapotrzebowanieService service) =>
        {
            var wynik = await service.OdrzucAsync(id, dto);
            return wynik.Success
                ? Results.Ok(wynik.Value)
                : MapujBlad(wynik.ErrorType, wynik.ErrorMessage);
        }).RequireAuthorization(p => p.RequireRole(RoleUzytkownika.Koordynator));

        // Aktualizacja statusu realizacji (Koordynator lub przypisany Magazynier + powiadomienie)
        app.MapPatch("/api/zapotrzebowania/{id}/stan", async (
            string id,
            ZmianaStanuDto dto,
            IZapotrzebowanieService service,
            ClaimsPrincipal user) =>
        {
            var login = user.Identity?.Name ?? string.Empty;
            var rola = user.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

            var wynik = await service.ZmienStanAsync(id, dto, login, rola);
            return wynik.Success
                ? Results.Ok(wynik.Value)
                : MapujBlad(wynik.ErrorType, wynik.ErrorMessage);
        }).RequireAuthorization(p => p.RequireRole(RoleUzytkownika.Koordynator, RoleUzytkownika.Magazynier));
        // Anulowanie zapotrzebowania przez przedstawiciela organizacji (np. Caritas)
        app.MapPost("/api/zapotrzebowania/{id}/anuluj", async (
            string id,
            AnulowanieZapotrzebowaniaDto? dto,
            IZapotrzebowanieService service,
            ClaimsPrincipal user) =>
        {
            var login = user.Identity?.Name ?? string.Empty;
            var nazwaOrg = user.FindFirstValue("NazwaOrganizacji") ?? string.Empty;

            var wynik = await service.AnulujAsync(id, dto, login, nazwaOrg);
            return wynik.Success
                ? Results.Ok(wynik.Value)
                : MapujBlad(wynik.ErrorType, wynik.ErrorMessage);
        }).RequireAuthorization(p => p.RequireRole(RoleUzytkownika.Organizacja));   
    }

    private static string PobierzNazweOperatora(ClaimsPrincipal user)
    {
        var nazwa = user.FindFirstValue("NazwaOrganizacji");
        if (!string.IsNullOrWhiteSpace(nazwa)) return nazwa;

        var login = user.Identity?.Name;
        return !string.IsNullOrWhiteSpace(login) ? login : "Nieznany";
    }

    private static IResult MapujBlad(ServiceErrorType errorType, string? message) => errorType switch
    {
        ServiceErrorType.BadRequest => Results.BadRequest(new { error = message }),
        ServiceErrorType.NotFound => Results.NotFound(new { error = message }),
        ServiceErrorType.Forbidden => Results.StatusCode(StatusCodes.Status403Forbidden),
        _ => Results.Problem(message)
    };
}
