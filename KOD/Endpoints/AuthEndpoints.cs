using BankZywnosci.DTOs;
using BankZywnosci.Models;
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
            var user = await authService.ZweryfikujUzytkownikaAsync(dto);
            if (user is null) return Results.Unauthorized();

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

        app.MapGet("/api/uzytkownicy/magazynierzy", async (IAuthService authService) =>
            Results.Ok(await authService.PobierzMagazynierowAsync()))
            .RequireAuthorization(p => p.RequireRole(RoleUzytkownika.Koordynator));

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

}
