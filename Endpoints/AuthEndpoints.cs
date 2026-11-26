using System.Security.Claims;
using BankZywnosci.Data;
using BankZywnosci.DTOs;
using BankZywnosci.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BankZywnosci.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        app.MapPost("/api/login", async (LoginDto dto, BankDbContext db, HttpContext http) =>
        {
            var user = await db.Uzytkownicy.FirstOrDefaultAsync(u => u.Login == dto.Login);
            if (user is null) return Results.Unauthorized();

            var hasher = new PasswordHasher<User>();
            var wynik = hasher.VerifyHashedPassword(user, user.HasloHash, dto.Haslo);
            if (wynik == PasswordVerificationResult.Failed) return Results.Unauthorized();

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

            return Results.Ok(new { user.Login, user.Rola, user.NazwaOrganizacji });
        });

        app.MapPost("/api/logout", async (HttpContext http) =>
        {
            await http.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Results.Ok();
        });

        app.MapGet("/api/me", (ClaimsPrincipal user) =>
        {
            if (user.Identity?.IsAuthenticated != true) return Results.Unauthorized();

            return Results.Ok(new
            {
                Login = user.Identity.Name,
                Rola = user.FindFirstValue(ClaimTypes.Role),
                NazwaOrganizacji = user.FindFirstValue("NazwaOrganizacji")
            });
        });
    }
}