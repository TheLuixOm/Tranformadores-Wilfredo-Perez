using Core.Application.Abstractions;
using Core.Application.Abstractions.Repositories;
using Core.Application.Common;
using Core.Application.Dtos;
using Core.Domain.Entities;
using Core.Domain.Exceptions;

namespace Core.Application.Services;

public interface IClienteService
{
    Task<IReadOnlyList<ClienteDto>> ListAsync(CancellationToken ct = default);

    Task<ClienteDto> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<ClienteDto> CreateAsync(CreateClienteRequest request, CancellationToken ct = default);

    Task<ClienteDto> UpdateAsync(Guid id, UpdateClienteRequest request, CancellationToken ct = default);

    Task DeactivateAsync(Guid id, CancellationToken ct = default);
}

public sealed class ClienteService : IClienteService
{
    private readonly IClienteRepository _clientes;
    private readonly IUnitOfWork _unitOfWork;

    public ClienteService(IClienteRepository clientes, IUnitOfWork unitOfWork)
    {
        _clientes = clientes;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<ClienteDto>> ListAsync(CancellationToken ct = default)
    {
        var clientes = await _clientes.ListAsync(ct);

        return clientes
            .Where(c => c.Activo)
            .OrderBy(c => c.NombreRazonSocial)
            .Select(Map)
            .ToList();
    }

    public async Task<ClienteDto> GetByIdAsync(Guid id, CancellationToken ct = default)
        => Map(await ObtenerActivoAsync(id, ct));

    public async Task<ClienteDto> CreateAsync(
        CreateClienteRequest request,
        CancellationToken ct = default)
    {
        var rifCedula = NormalizarRifCedula(request.RifCedula);
        var nombre = NormalizarNombre(request.NombreRazonSocial);
        var telefono = NormalizarTelefono(request.Telefono);
        var direccion = NormalizarDireccion(request.Direccion);
        var correo = NormalizarCorreo(request.Correo);

        if (await _clientes.ExistsRifCedulaAsync(rifCedula, null, ct))
        {
            throw new ConflictException($"Ya existe un cliente activo con el RIF/cédula '{rifCedula}'.");
        }

        var cliente = new Cliente
        {
            RifCedula = rifCedula,
            NombreRazonSocial = nombre,
            Telefono = telefono,
            Direccion = direccion,
            Correo = correo,
            Activo = true
        };

        await _clientes.AddAsync(cliente, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return Map(cliente);
    }

    public async Task<ClienteDto> UpdateAsync(
        Guid id,
        UpdateClienteRequest request,
        CancellationToken ct = default)
    {
        var cliente = await ObtenerActivoAsync(id, ct);

        var nombre = NormalizarNombre(request.NombreRazonSocial);
        var telefono = NormalizarTelefono(request.Telefono);
        var direccion = NormalizarDireccion(request.Direccion);
        var correo = NormalizarCorreo(request.Correo);

        // El RIF/cédula es inmutable: no forma parte de UpdateClienteRequest.
        cliente.NombreRazonSocial = nombre;
        cliente.Telefono = telefono;
        cliente.Direccion = direccion;
        cliente.Correo = correo;

        await _unitOfWork.SaveChangesAsync(ct);

        return Map(cliente);
    }

    public async Task DeactivateAsync(Guid id, CancellationToken ct = default)
    {
        var cliente = await ObtenerActivoAsync(id, ct);

        // Se desactiva en lugar de borrar: las órdenes de reparación históricas lo referencian.
        cliente.Activo = false;

        await _unitOfWork.SaveChangesAsync(ct);
    }

    private async Task<Cliente> ObtenerActivoAsync(Guid id, CancellationToken ct)
    {
        var cliente = await _clientes.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Cliente", id);

        if (!cliente.Activo)
        {
            throw new NotFoundException("Cliente", id);
        }

        return cliente;
    }

    private static string NormalizarRifCedula(string? rifCedula)
    {
        Guard.Required(rifCedula, "RifCedula", "El RIF/cédula es obligatorio.");

        var normalizado = rifCedula!.Trim();
        Guard.MaxLength(normalizado, 20, "RifCedula", "El RIF/cédula no puede superar los 20 caracteres.");

        return normalizado;
    }

    private static string NormalizarNombre(string? nombre)
    {
        Guard.Required(nombre, "NombreRazonSocial", "El nombre o razón social es obligatorio.");

        var normalizado = nombre!.Trim();
        Guard.MaxLength(
            normalizado,
            200,
            "NombreRazonSocial",
            "El nombre o razón social no puede superar los 200 caracteres.");

        return normalizado;
    }

    private static string NormalizarTelefono(string? telefono)
    {
        Guard.Required(telefono, "Telefono", "El teléfono es obligatorio.");

        var normalizado = telefono!.Trim();
        Guard.MaxLength(normalizado, 30, "Telefono", "El teléfono no puede superar los 30 caracteres.");

        return normalizado;
    }

    private static string NormalizarDireccion(string? direccion)
    {
        Guard.Required(direccion, "Direccion", "La dirección es obligatoria.");

        var normalizada = direccion!.Trim();
        Guard.MaxLength(normalizada, 300, "Direccion", "La dirección no puede superar los 300 caracteres.");

        return normalizada;
    }

    private static string? NormalizarCorreo(string? correo)
    {
        if (string.IsNullOrWhiteSpace(correo))
        {
            return null;
        }

        var normalizado = correo.Trim();
        Guard.MaxLength(normalizado, 200, "Correo", "El correo no puede superar los 200 caracteres.");

        return normalizado;
    }

    private static ClienteDto Map(Cliente cliente) => new(
        cliente.Id,
        cliente.RifCedula,
        cliente.NombreRazonSocial,
        cliente.Telefono,
        cliente.Direccion,
        cliente.Correo,
        cliente.Activo);
}
