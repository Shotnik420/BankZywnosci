using System.Security.Claims;
using BankZywnosci.Data;
using BankZywnosci.DTOs;
using BankZywnosci.Models;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;

namespace BankZywnosci.Endpoints;

public static class BankEndpoints
{
    public static void MapBankEndpoints(this WebApplication app)
    {
        app.MapGet("/api/produkty", async (BankDbContext db) =>
            await db.Produkty.ToListAsync())
            .RequireAuthorization();

        app.MapGet("/api/zapotrzebowania", async (BankDbContext db, ClaimsPrincipal user) =>
        {
            var isAdmin = user.IsInRole("Admin");
            var nazwaOrg = user.FindFirstValue("NazwaOrganizacji") ?? "";

            var query = db.Zapotrzebowania.AsQueryable();
            if (!isAdmin)
            {
                query = query.Where(z => z.Odbiorca == nazwaOrg);
            }

            var lista = await query
                .OrderByDescending(z => z.DataUtworzenia)
                .ToListAsync();

            return lista.Select(z => new
            {
                Id = z.Id.ToString(),
                z.Odbiorca,
                z.NazwaProduktu,
                z.Ilosc,
                z.StanRealizacji,
                z.DataUtworzenia
            });
        }).RequireAuthorization();

        app.MapPost("/api/zapotrzebowania", async (NoweZapotrzebowanieDto dto, BankDbContext db, ClaimsPrincipal user) =>
        {
            var nazwaOrg = user.FindFirstValue("NazwaOrganizacji") ?? "Nieznana organizacja";

            var zapotrzebowanie = new Zapotrzebowanie
            {
                Odbiorca = nazwaOrg,
                NazwaProduktu = dto.NazwaProduktu,
                Ilosc = dto.Ilosc,
                StanRealizacji = 0,
                DataUtworzenia = DateTime.UtcNow
            };

            db.Zapotrzebowania.Add(zapotrzebowanie);
            await db.SaveChangesAsync();

            return Results.Created($"/api/zapotrzebowania/{zapotrzebowanie.Id}", new
            {
                Id = zapotrzebowanie.Id.ToString(),
                zapotrzebowanie.Odbiorca,
                zapotrzebowanie.NazwaProduktu,
                zapotrzebowanie.Ilosc,
                zapotrzebowanie.StanRealizacji,
                zapotrzebowanie.DataUtworzenia
            });
        }).RequireAuthorization();

        // Tylko Admin może zmieniać stan realizacji
        app.MapPatch("/api/zapotrzebowania/{id}/stan", async (string id, ZmianaStanuDto dto, BankDbContext db) =>
        {
            if (!ObjectId.TryParse(id, out var objectId)) return Results.BadRequest();

            var zap = await db.Zapotrzebowania.FirstOrDefaultAsync(z => z.Id == objectId);
            if (zap is null) return Results.NotFound();

            zap.StanRealizacji = dto.StanRealizacji;
            await db.SaveChangesAsync();

            return Results.Ok();
        }).RequireAuthorization(p => p.RequireRole("Admin"));
    }
}