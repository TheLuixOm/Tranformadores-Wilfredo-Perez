using System.Text.Json.Serialization;
using Core.Application.Abstractions.Security;
using FluentValidation.AspNetCore;
using Microsoft.OpenApi;
using Presentation.API.Conventions;
using Presentation.API.Controllers;
using Presentation.API.Security;

namespace Presentation.API;

public static class DependencyInjection
{
    public static IServiceCollection AddPresentation(
        this IServiceCollection services,
        IWebHostEnvironment environment)
    {
        services
            .AddControllers(options =>
            {
                // El controlador de diagnóstico no existe fuera de Development.
                if (!environment.IsDevelopment())
                {
                    options.Conventions.Add(
                        new RemoveControllerConvention(typeof(DiagnosticsController)));
                }
            })
            .AddJsonOptions(options =>
            {
                // Los enums viajan como texto (por ejemplo "EnReparacion") y no como números.
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });

        services.AddFluentValidationAutoValidation();
        services.AddEndpointsApiExplorer();
        services.AddProblemDetails();
        services.AddAuthorization();

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUser>();

        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Transformadores Wilfredo Pérez — API",
                Version = "v1",
                Description =
                    "Inventario, compras y órdenes de reparación de transformadores. Fases 1–2."
            });
        });

        return services;
    }
}
