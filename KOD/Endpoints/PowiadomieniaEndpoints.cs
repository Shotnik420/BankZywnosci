using System.Security.Claims;
using BankZywnosci.DTOs;
using BankZywnosci.Models;
using BankZywnosci.Repositories.Interfaces;
using BankZywnosci.Services;
using BankZywnosci.Services.Interfaces;

namespace BankZywnosci.Endpoints;

public static class PowiadomieniaEndpoints
{
    public static void MapPowiadomieniaEndpoints(this WebApplication app)
    {
        app.MapGet("/api/powiadomienia", async (IPowiadomienieService service, ClaimsPrincipal user) =>
        {
            var nazwaOrg = user.FindFirstValue("NazwaOrganizacji") ?? string.Empty;
            var lista = await service.PobierzDlaOrganizacjiAsync(nazwaOrg);
            return Results.Ok(lista);
        }).RequireAuthorization();

        static async Task<IResult> UsunPowiadomienieAsync(
            string id,
            IPowiadomienieService service,
            ClaimsPrincipal user)
        {
            var nazwaOrg = user.FindFirstValue("NazwaOrganizacji") ?? string.Empty;
            var wynik = await service.OznaczJakoPrzeczytaneAsync(id, nazwaOrg);

            if (wynik.Success) return Results.NoContent();

            return wynik.ErrorType switch
            {
                ServiceErrorType.BadRequest => Results.BadRequest(new { error = wynik.ErrorMessage }),
                ServiceErrorType.NotFound => Results.NotFound(new { error = wynik.ErrorMessage }),
                ServiceErrorType.Forbidden => Results.StatusCode(StatusCodes.Status403Forbidden),
                _ => Results.Problem(wynik.ErrorMessage)
            };
        }

        app.MapDelete("/api/powiadomienia/{id}", UsunPowiadomienieAsync)
            .RequireAuthorization(p => p.RequireRole(RoleUzytkownika.Organizacja));

        app.MapPatch("/api/powiadomienia/{id}/przeczytaj", UsunPowiadomienieAsync)
            .RequireAuthorization(p => p.RequireRole(RoleUzytkownika.Organizacja));

        static async Task<IResult> UsunWszystkiePowiadomieniaAsync(
            IPowiadomienieService service,
            ClaimsPrincipal user)
        {
            var nazwaOrg = user.FindFirstValue("NazwaOrganizacji") ?? string.Empty;
            await service.OznaczWszystkieJakoPrzeczytaneAsync(nazwaOrg);
            return Results.NoContent();
        }

        app.MapDelete("/api/powiadomienia", UsunWszystkiePowiadomieniaAsync)
            .RequireAuthorization(p => p.RequireRole(RoleUzytkownika.Organizacja));

        app.MapPatch("/api/powiadomienia/przeczytaj-wszystkie", UsunWszystkiePowiadomieniaAsync)
            .RequireAuthorization(p => p.RequireRole(RoleUzytkownika.Organizacja));

        // Zwraca alerty tylko dla roli Koordynator (lub zgodnie z Twoją autoryzacją)
        app.MapGet("/api/powiadomienia/alerty-waznosci", async (IPowiadomienieService service) =>
        {
            var alerty = await service.PobierzAlertyWaznosciDlaKoordynatoraAsync(7);
            return Results.Ok(alerty);
        });

        app.MapGet("/api/powiadomienia/magazynierzy", async (IUserRepository userRepository) =>
        {
            var magazynierzy = await userRepository.PobierzPoRoliAsync("Magazynier");
            var wynik = magazynierzy
                .Select(u => new
                {
                    login = u.Login,
                    nazwaOrganizacji = u.NazwaOrganizacji
                })
                .ToList();

            return Results.Ok(wynik);
        });

        app.MapPost("/api/powiadomienia/przypisz-utylizacje", async (
            PrzypiszUtylizacjeRequest request,
            IPowiadomienieService service) =>
        {
            var wynik = await service.PrzypiszUtylizacjeAsync(request);
            if (wynik.Success) return Results.Ok();

            return wynik.ErrorType switch
            {
                ServiceErrorType.BadRequest => Results.BadRequest(new { error = wynik.ErrorMessage }),
                ServiceErrorType.NotFound => Results.NotFound(new { error = wynik.ErrorMessage }),
                _ => Results.Problem(wynik.ErrorMessage)
            };
        });

        app.MapPost("/api/powiadomienia/{id}/potwierdz-utylizacje", async (
    string id,
    IPowiadomienieService service,
    ClaimsPrincipal user) =>
        {
            var nazwaOrg = user.FindFirstValue("NazwaOrganizacji") ?? string.Empty;
            var wynik = await service.PotwierdzUtylizacjeAsync(id, nazwaOrg);

            if (wynik.Success) return Results.Ok();

            return wynik.ErrorType switch
            {
                ServiceErrorType.BadRequest => Results.BadRequest(new { error = wynik.ErrorMessage }),
                ServiceErrorType.NotFound => Results.NotFound(new { error = wynik.ErrorMessage }),
                ServiceErrorType.Forbidden => Results.StatusCode(StatusCodes.Status403Forbidden),
                _ => Results.Problem(wynik.ErrorMessage)
            };
        }).RequireAuthorization();

    }
}