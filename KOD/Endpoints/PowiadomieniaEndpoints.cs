using System.Security.Claims;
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

        app.MapPatch("/api/powiadomienia/{id}/przeczytaj", async (
            string id,
            IPowiadomienieService service,
            ClaimsPrincipal user) =>
        {
            var nazwaOrg = user.FindFirstValue("NazwaOrganizacji") ?? string.Empty;
            var wynik = await service.OznaczJakoPrzeczytaneAsync(id, nazwaOrg);

            if (wynik.Success) return Results.Ok();

            return wynik.ErrorType switch
            {
                ServiceErrorType.BadRequest => Results.BadRequest(new { error = wynik.ErrorMessage }),
                ServiceErrorType.NotFound => Results.NotFound(new { error = wynik.ErrorMessage }),
                ServiceErrorType.Forbidden => Results.StatusCode(StatusCodes.Status403Forbidden),
                _ => Results.Problem(wynik.ErrorMessage)
            };
        }).RequireAuthorization();

        app.MapPatch("/api/powiadomienia/przeczytaj-wszystkie", async (
            IPowiadomienieService service,
            ClaimsPrincipal user) =>
        {
            var nazwaOrg = user.FindFirstValue("NazwaOrganizacji") ?? string.Empty;
            await service.OznaczWszystkieJakoPrzeczytaneAsync(nazwaOrg);
            return Results.Ok();
        }).RequireAuthorization();
    }
}
