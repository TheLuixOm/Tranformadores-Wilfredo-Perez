using Core.Application.Abstractions.Repositories;
using Core.Domain.Entities;
using Core.Domain.Exceptions;

namespace Core.Application.Common;

/// <summary>
/// En Fase 1–2 no existe <c>ICurrentUser</c> (llega con JWT en Fase 3).
/// La auditoría y los movimientos usan el administrador sembrado en Development.
/// </summary>
internal static class SistemaUsuario
{
    public const string AdminCorreo = "admin@twp.local";

    public static async Task<Usuario> ObtenerAdminAsync(
        IUsuarioRepository usuarios,
        CancellationToken ct)
        => await usuarios.GetByCorreoAsync(AdminCorreo, ct)
           ?? throw new NotFoundException(
               "No existe el usuario administrador sembrado (admin@twp.local). Ejecute el seeding de desarrollo.");
}
