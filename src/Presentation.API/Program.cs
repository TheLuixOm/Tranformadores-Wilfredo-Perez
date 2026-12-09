using Core.Application;
using Infrastructure;
using Infrastructure.Persistence.Seed;
using Presentation.API;
using Presentation.API.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddPresentation(builder.Environment, builder.Configuration);

var app = builder.Build();

// Primero el middleware: cualquier excepción posterior queda en problem+json.
app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    // Aplica migraciones y siembra datos de demostración (idempotente).
    await app.Services.MigrateAndSeedDevelopmentAsync();

    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseHttpsRedirection();
}

// Autenticación siempre antes de autorización.
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
