using System.Security.Claims;
using BankZywnosci.Data;
using BankZywnosci.Endpoints;
using BankZywnosci.Repositories;
using BankZywnosci.Repositories.Interfaces;
using BankZywnosci.Services;
using BankZywnosci.Services.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

// Warstwa danych (MongoDB + EF Core)
var mongoConnection = builder.Configuration.GetConnectionString("MongoDb") ?? "mongodb://localhost:27017";
var mongoClient = new MongoClient(mongoConnection);
builder.Services.AddDbContext<BankDbContext>(options =>
    options.UseMongoDB(mongoClient, "BankZywnosciDb"));

// Warstwa repozytoriów (Data Access Layer)
builder.Services.AddScoped<IKategoriaRepository, KategoriaRepository>();
builder.Services.AddScoped<IProduktRepository, ProduktRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IPasswordResetTokenRepository, PasswordResetTokenRepository>();
builder.Services.AddScoped<IZapotrzebowanieRepository, ZapotrzebowanieRepository>();
builder.Services.AddScoped<IPowiadomienieRepository, PowiadomienieRepository>();
builder.Services.AddScoped<IRuchMagazynowyRepository, RuchMagazynowyRepository>();

// Warstwa serwisów (Business Logic Layer)
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IProduktService, ProduktService>();
builder.Services.AddScoped<IDoborAsortymentuService, DoborAsortymentuService>();
builder.Services.AddScoped<IPowiadomienieService, PowiadomienieService>();
builder.Services.AddScoped<IZapotrzebowanieService, ZapotrzebowanieService>();
builder.Services.AddScoped<IRuchMagazynowyService, RuchMagazynowyService>();
builder.Services.AddScoped<IRaportPrzeplywuService, RaportPrzeplywuService>();

// Uwierzytelnianie i autoryzacja (Cookie Auth)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Events.OnValidatePrincipal = async context =>
        {
            var login = context.Principal?.Identity?.Name;
            var userRepository = context.HttpContext.RequestServices
                .GetRequiredService<IUserRepository>();
            var user = string.IsNullOrWhiteSpace(login)
                ? null
                : await userRepository.PobierzPoLoginieAsync(login);
            var role = context.Principal?.FindFirstValue(ClaimTypes.Role);
            var organizationName = context.Principal?.FindFirstValue("NazwaOrganizacji");

            if (user is null || user.Rola != role || user.NazwaOrganizacji != organizationName)
            {
                context.RejectPrincipal();
                await context.HttpContext.SignOutAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme);
            }
        };
        options.Events.OnRedirectToLogin = ctx =>
        {
            ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToAccessDenied = ctx =>
        {
            ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "BankZywnosci API",
        Version = "v1"
    });
});

var app = builder.Build();

app.UseSwagger();
app.MapGet("/swagger", () => Results.Content("""
<!doctype html>
<html lang="en">
<head>
  <meta charset="utf-8" />
  <title>BankZywnosci Swagger</title>
  <link rel="stylesheet" href="https://unpkg.com/swagger-ui-dist@5/swagger-ui.css" />
</head>
<body>
  <div id="swagger-ui"></div>
  <script src="https://unpkg.com/swagger-ui-dist@5/swagger-ui-bundle.js"></script>
  <script>
    window.ui = SwaggerUIBundle({
      url: '/swagger/v1/swagger.json',
      dom_id: '#swagger-ui'
    });
  </script>
</body>
</html>
""", "text/html")).ExcludeFromDescription();

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BankDbContext>();
    DbInitializer.Seed(db);
}

// Warstwa prezentacji / API (Minimal API)
app.MapAuthEndpoints();
app.MapBankEndpoints();
app.MapPowiadomieniaEndpoints();
app.MapRaportyEndpoints();

app.Run();
