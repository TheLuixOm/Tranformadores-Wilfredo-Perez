using System.Text;
using Core.Application.Abstractions.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Presentation.API.Middleware;

namespace Presentation.API.Security;

public static class AuthenticationExtensions
{
    /// <summary>
    /// Configura la validación del JWT (D-F3-02) y los 401/403 en RFC 7807 (D-F3-04).
    /// </summary>
    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration,
        IWebHostEnvironment environment)
    {
        var jwt = configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()
            ?? throw new InvalidOperationException(
                $"Falta la sección de configuración '{JwtSettings.SectionName}'.");

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;
                options.RequireHttpsMetadata = !environment.IsDevelopment();
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                    ClockSkew = TimeSpan.Zero,
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                    RoleClaimType = "role",
                    NameClaimType = "name"
                };

                options.Events = new JwtBearerEvents
                {
                    OnChallenge = context =>
                    {
                        context.HandleResponse();
                        return ProblemDetailsAuthWriter.EscribirAsync(
                            context.HttpContext,
                            StatusCodes.Status401Unauthorized,
                            "No autenticado",
                            "Se requiere un token JWT válido para acceder a este recurso.",
                            wwwAuthenticate: "Bearer");
                    },
                    OnForbidden = context =>
                        ProblemDetailsAuthWriter.EscribirAsync(
                            context.HttpContext,
                            StatusCodes.Status403Forbidden,
                            "Acceso denegado",
                            "El usuario autenticado no tiene permisos para este recurso.")
                };
            });

        return services;
    }
}
