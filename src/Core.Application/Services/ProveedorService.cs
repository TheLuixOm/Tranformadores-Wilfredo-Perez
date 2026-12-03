using Core.Application.Abstractions;
using Core.Application.Abstractions.Repositories;
using Core.Application.Common;
using Core.Application.Dtos;
using Core.Domain.Entities;
using Core.Domain.Exceptions;

namespace Core.Application.Services;

public interface IProveedorService
{
    Task<IReadOnlyList<ProveedorDto>> ListAsync(CancellationToken ct = default);

    Task<ProveedorDto> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<ProveedorDto> CreateAsync(CreateProveedorRequest request, CancellationToken ct = default);

    Task<ProveedorDto> UpdateAsync(Guid id, UpdateProveedorRequest request, CancellationToken ct = default);

    Task DeactivateAsync(Guid id, CancellationToken ct = default);
}

public sealed class ProveedorService : IProveedorService
{
    private readonly IProveedorRepository _proveedores;
    private readonly IUnitOfWork _unitOfWork;

    public ProveedorService(IProveedorRepository proveedores, IUnitOfWork unitOfWork)
    {
        _proveedores = proveedores;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<ProveedorDto>> ListAsync(CancellationToken ct = default)
    {
        var proveedores = await _proveedores.ListAsync(ct);

        return proveedores
            .Where(p => p.Activo)
            .OrderBy(p => p.RazonSocial)
            .Select(Map)
            .ToList();
    }

    public async Task<ProveedorDto> GetByIdAsync(Guid id, CancellationToken ct = default)
        => Map(await ObtenerActivoAsync(id, ct));

    public async Task<ProveedorDto> CreateAsync(
        CreateProveedorRequest request,
        CancellationToken ct = default)
    {
        var rif = NormalizarRif(request.Rif);
        var razonSocial = NormalizarRazonSocial(request.RazonSocial);
        var telefono = NormalizarTelefono(request.Telefono);
        var correo = NormalizarCorreo(request.Correo);
        var direccion = NormalizarDireccion(request.Direccion);

        if (await _proveedores.ExistsRifAsync(rif, null, ct))
        {
            throw new ConflictException($"Ya existe un proveedor activo con el RIF '{rif}'.");
        }

        var proveedor = new Proveedor
        {
            Rif = rif,
            RazonSocial = razonSocial,
            Telefono = telefono,
            Correo = correo,
            Direccion = direccion,
            Activo = true
        };

        await _proveedores.AddAsync(proveedor, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return Map(proveedor);
    }

    public async Task<ProveedorDto> UpdateAsync(
        Guid id,
        UpdateProveedorRequest request,
        CancellationToken ct = default)
    {
        var proveedor = await ObtenerActivoAsync(id, ct);

        var rif = NormalizarRif(request.Rif);
        var razonSocial = NormalizarRazonSocial(request.RazonSocial);
        var telefono = NormalizarTelefono(request.Telefono);
        var correo = NormalizarCorreo(request.Correo);
        var direccion = NormalizarDireccion(request.Direccion);

        if (await _proveedores.ExistsRifAsync(rif, id, ct))
        {
            throw new ConflictException($"Ya existe otro proveedor activo con el RIF '{rif}'.");
        }

        proveedor.Rif = rif;
        proveedor.RazonSocial = razonSocial;
        proveedor.Telefono = telefono;
        proveedor.Correo = correo;
        proveedor.Direccion = direccion;

        await _unitOfWork.SaveChangesAsync(ct);

        return Map(proveedor);
    }

    public async Task DeactivateAsync(Guid id, CancellationToken ct = default)
    {
        var proveedor = await ObtenerActivoAsync(id, ct);

        // Se desactiva en lugar de borrar: las órdenes de compra históricas siguen siendo válidas.
        proveedor.Activo = false;

        await _unitOfWork.SaveChangesAsync(ct);
    }

    private async Task<Proveedor> ObtenerActivoAsync(Guid id, CancellationToken ct)
    {
        var proveedor = await _proveedores.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Proveedor", id);

        if (!proveedor.Activo)
        {
            throw new NotFoundException("Proveedor", id);
        }

        return proveedor;
    }

    private static string NormalizarRif(string? rif)
    {
        Guard.Required(rif, "Rif", "El RIF es obligatorio.");

        var normalizado = rif!.Trim();
        Guard.MaxLength(normalizado, 20, "Rif", "El RIF no puede superar los 20 caracteres.");

        return normalizado;
    }

    private static string NormalizarRazonSocial(string? razonSocial)
    {
        Guard.Required(razonSocial, "RazonSocial", "La razón social es obligatoria.");

        var normalizada = razonSocial!.Trim();
        Guard.MaxLength(normalizada, 200, "RazonSocial", "La razón social no puede superar los 200 caracteres.");

        return normalizada;
    }

    private static string NormalizarTelefono(string? telefono)
    {
        Guard.Required(telefono, "Telefono", "El teléfono es obligatorio.");

        var normalizado = telefono!.Trim();
        Guard.MaxLength(normalizado, 30, "Telefono", "El teléfono no puede superar los 30 caracteres.");

        return normalizado;
    }

    private static string NormalizarCorreo(string? correo)
    {
        Guard.Required(correo, "Correo", "El correo es obligatorio.");

        var normalizado = correo!.Trim();
        Guard.MaxLength(normalizado, 200, "Correo", "El correo no puede superar los 200 caracteres.");

        return normalizado;
    }

    private static string NormalizarDireccion(string? direccion)
    {
        Guard.Required(direccion, "Direccion", "La dirección es obligatoria.");

        var normalizada = direccion!.Trim();
        Guard.MaxLength(normalizada, 300, "Direccion", "La dirección no puede superar los 300 caracteres.");

        return normalizada;
    }

    private static ProveedorDto Map(Proveedor proveedor) => new(
        proveedor.Id,
        proveedor.Rif,
        proveedor.RazonSocial,
        proveedor.Telefono,
        proveedor.Correo,
        proveedor.Direccion,
        proveedor.Activo);
}
