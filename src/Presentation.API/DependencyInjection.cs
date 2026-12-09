using System.Text.Json.Serialization;
using Core.Application.Abstractions.Security;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;
using Presentation.API.Conventions;
using Presentation.API.Controllers;
using Presentation.API.Security;

namespace Presentation.API;

public static class DependencyInjection
{
    public static IServiceCollection AddPresentation(
        this IServiceCollection services,
        IWebHostEnvironment environment,
        IConfiguration configuration)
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

        services.AddJwtAuthentication(configuration, environment);
        services.AddAuthorization(options =>
        {
            // Todo endpoint exige token salvo que marque [AllowAnonymous].
            options.FallbackPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();
        });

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

            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Name = "Authorization",
                Description = "Pegue el token JWT (sin el prefijo 'Bearer')."
            });

            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", document)] = []
            });
        });

        return services;
    }
}
