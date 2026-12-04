namespace Core.Application.Dtos;

public sealed record ClienteDto(
    Guid Id,
    string RifCedula,
    string NombreRazonSocial,
    string Telefono,
    string Direccion,
    string? Correo,
    bool IsDeleted);

public sealed record CreateClienteRequest(
    string RifCedula,
    string NombreRazonSocial,
    string Telefono,
    string Direccion,
    string? Correo);

/// <summary>El RIF/cédula es inmutable; no se incluye en la actualización.</summary>
public sealed record UpdateClienteRequest(
    string NombreRazonSocial,
    string Telefono,
    string Direccion,
    string? Correo);
