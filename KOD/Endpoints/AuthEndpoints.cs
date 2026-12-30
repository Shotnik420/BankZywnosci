using BankZywnosci.DTOs;
using BankZywnosci.Models;
using BankZywnosci.Services;
using BankZywnosci.Repositories.Interfaces;
using BankZywnosci.Services.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace BankZywnosci.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        app.MapPost("/api/login", async (LoginDto dto, IAuthService authService, HttpContext http) =>
        {
            var wynik = await authService.ZweryfikujUzytkownikaAsync(dto);
            if (!wynik.Success)
            {
                return wynik.ErrorType == ServiceErrorType.Forbidden
                    ? Results.Json(new { error = wynik.ErrorMessage }, statusCode: StatusCodes.Status403Forbidden)
                    : Results.Json(new { error = wynik.ErrorMessage }, statusCode: StatusCodes.Status401Unauthorized);
            }

            var user = wynik.Value!;
            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, user.Login),
                new(ClaimTypes.Role, user.Rola),
                new("NazwaOrganizacji", user.NazwaOrganizacji)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await http.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity));

            return Results.Ok(user);
        });

        app.MapPost("/api/logout", async (HttpContext http) =>
        {
            await http.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Results.Ok();
        });

        app.MapGet("/api/me", (ClaimsPrincipal user) =>
        {
            if (user.Identity?.IsAuthenticated != true) return Results.Unauthorized();

            return Results.Ok(new UserInfoDto(
                user.Identity.Name ?? string.Empty,
                user.FindFirstValue(ClaimTypes.Role) ?? string.Empty,
                user.FindFirstValue("NazwaOrganizacji") ?? string.Empty));
        });

        app.MapPost("/api/register", async (RegisterDto dto, IAuthService authService) =>
        {
            var wynik = await authService.ZarejestrujUzytkownikaAsync(dto);
            return wynik.Success
                ? Results.Created($"/api/uzytkownicy/{wynik.Value!.Login}", wynik.Value)
                : MapujBlad(wynik.ErrorType, wynik.ErrorMessage);
        });

        app.MapPost("/api/password-reset/request", async (
            PasswordResetRequestDto dto,
            IAuthService authService,
            IHostEnvironment env) =>
        {
            var wynik = await authService.PoprosOResetHaslaAsync(dto, env.IsDevelopment());
            return wynik.Success
                ? Results.Ok(wynik.Value)
                : MapujBlad(wynik.ErrorType, wynik.ErrorMessage);
        });

        app.MapPost("/api/password-reset/confirm", async (
            PasswordResetConfirmDto dto,
            IAuthService authService) =>
        {
            var wynik = await authService.ZatwierdzResetHaslaAsync(dto);
            return wynik.Success
                ? Results.Ok(new { message = "Hasło zostało pomyślnie zmienione. Możesz się teraz zalogować." })
                : MapujBlad(wynik.ErrorType, wynik.ErrorMessage);
        });

        app.MapGet("/api/wnioski-rejestracji", async (IAuthService authService) =>
            Results.Ok(await authService.PobierzWnioskiRejestracjiAsync()))
            .RequireAuthorization(p => p.RequireRole(RoleUzytkownika.Koordynator));

        app.MapPost("/api/wnioski-rejestracji/{login}/akceptuj", async (
            string login,
            IAuthService authService,
            ClaimsPrincipal user) =>
        {
            var koordynatorLogin = user.Identity?.Name ?? string.Empty;
            var wynik = await authService.AkceptujWniosekRejestracjiAsync(login, koordynatorLogin);
            return wynik.Success
                ? Results.Ok(wynik.Value)
                : MapujBlad(wynik.ErrorType, wynik.ErrorMessage);
        }).RequireAuthorization(p => p.RequireRole(RoleUzytkownika.Koordynator));

        app.MapPost("/api/wnioski-rejestracji/{login}/odrzuc", async (
            string login,
            OdrzucenieWnioskuDto dto,
            IAuthService authService,
            ClaimsPrincipal user) =>
        {
            var koordynatorLogin = user.Identity?.Name ?? string.Empty;
            var wynik = await authService.OdrzucWniosekRejestracjiAsync(login, dto, koordynatorLogin);
            return wynik.Success
                ? Results.Ok(wynik.Value)
                : MapujBlad(wynik.ErrorType, wynik.ErrorMessage);
        }).RequireAuthorization(p => p.RequireRole(RoleUzytkownika.Koordynator));

        app.MapGet("/api/uzytkownicy/magazynierzy", async (IAuthService authService) =>
            Results.Ok(await authService.PobierzMagazynierowAsync()))
            .RequireAuthorization(p => p.RequireRole(RoleUzytkownika.Koordynator));

        app.MapGet("/api/uzytkownicy", async (IAuthService authService) =>
            Results.Ok(await authService.PobierzKontaAsync()))
            .RequireAuthorization(p => p.RequireRole(RoleUzytkownika.Koordynator));

        app.MapPost("/api/uzytkownicy/nowe-konto-organizacji", async (IAuthService authService) =>
        {
            var wynik = await authService.UtworzKontoOrganizacjiAsync();
            return wynik.Success
                ? Results.Ok(wynik.Value)
                : MapujBlad(wynik.ErrorType, wynik.ErrorMessage);
        }).RequireAuthorization(p => p.RequireRole(RoleUzytkownika.Koordynator));

        app.MapPut("/api/uzytkownicy/{login}", async (
            string login,
            EdycjaKontaDto dto,
            IAuthService authService,
            HttpContext http) =>
        {
            var wynik = await authService.EdytujKontoAsync(login, dto);
            if (!wynik.Success)
            {
                return MapujBlad(wynik.ErrorType, wynik.ErrorMessage);
            }

            var konto = wynik.Value!;
            if (string.Equals(http.User.Identity?.Name, login, StringComparison.Ordinal))
            {
                var claims = new List<Claim>
                {
                    new(ClaimTypes.Name, konto.Login),
                    new(ClaimTypes.Role, konto.Rola),
                    new("NazwaOrganizacji", konto.NazwaOrganizacji)
                };
                var identity = new ClaimsIdentity(
                    claims,
                    CookieAuthenticationDefaults.AuthenticationScheme);
                await http.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(identity));
            }

            return Results.Ok(konto);
        }).RequireAuthorization(p => p.RequireRole(RoleUzytkownika.Koordynator));

        app.MapDelete("/api/uzytkownicy/{login}", async (
            string login,
            IAuthService authService,
            ClaimsPrincipal user) =>
        {
            var wynik = await authService.UsunKontoAsync(
                login,
                user.Identity?.Name ?? string.Empty);
            return wynik.Success
                ? Results.NoContent()
                : MapujBlad(wynik.ErrorType, wynik.ErrorMessage);
        }).RequireAuthorization(p => p.RequireRole(RoleUzytkownika.Koordynator));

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
    }

    private static IResult MapujBlad(ServiceErrorType errorType, string? message) => errorType switch
    {
        ServiceErrorType.BadRequest => Results.BadRequest(new { error = message }),
        ServiceErrorType.NotFound => Results.NotFound(new { error = message }),
        ServiceErrorType.Forbidden => Results.StatusCode(StatusCodes.Status403Forbidden),
        _ => Results.Problem(message)
    };
        
    }


