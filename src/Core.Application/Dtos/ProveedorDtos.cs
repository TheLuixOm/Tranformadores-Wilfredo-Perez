namespace Core.Application.Dtos;

public sealed record ProveedorDto(
    Guid Id,
    string Rif,
    string RazonSocial,
    string Telefono,
    string Correo,
    string Direccion,
    bool IsDeleted);

public sealed record CreateProveedorRequest(
    string Rif,
    string RazonSocial,
    string Telefono,
    string Correo,
    string Direccion);

public sealed record UpdateProveedorRequest(
    string Rif,
    string RazonSocial,
    string Telefono,
    string Correo,
    string Direccion);
