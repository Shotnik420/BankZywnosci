using System.Security.Claims;
using BankZywnosci.Models;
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
    }
}
