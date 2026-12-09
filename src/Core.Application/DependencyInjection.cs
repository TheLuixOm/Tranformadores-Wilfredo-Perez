using Core.Application.Services;
using Core.Application.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Core.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();

        services.AddScoped<ICategoriaService, CategoriaService>();
        services.AddScoped<IProveedorService, ProveedorService>();
        services.AddScoped<IClienteService, ClienteService>();
        services.AddScoped<IMaterialService, MaterialService>();
        services.AddScoped<ITransformadorService, TransformadorService>();
        services.AddScoped<IInventarioService, InventarioService>();
        services.AddScoped<IOrdenReparacionService, OrdenReparacionService>();
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}
