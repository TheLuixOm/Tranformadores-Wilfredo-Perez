using Core.Application.Abstractions;
using Core.Application.Abstractions.Repositories;
using Core.Application.Common;
using Core.Application.Dtos;
using Core.Domain.Entities;
using Core.Domain.Exceptions;

namespace Core.Application.Services;

public interface ICategoriaService
{
    Task<IReadOnlyList<CategoriaDto>> ListAsync(CancellationToken ct = default);

    Task<CategoriaDto> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<CategoriaDto> CreateAsync(CreateCategoriaRequest request, CancellationToken ct = default);

    Task<CategoriaDto> UpdateAsync(Guid id, UpdateCategoriaRequest request, CancellationToken ct = default);

    Task DeactivateAsync(Guid id, CancellationToken ct = default);
}

public sealed class CategoriaService : ICategoriaService
{
    private readonly ICategoriaRepository _categorias;
    private readonly IUnitOfWork _unitOfWork;

    public CategoriaService(ICategoriaRepository categorias, IUnitOfWork unitOfWork)
    {
        _categorias = categorias;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<CategoriaDto>> ListAsync(CancellationToken ct = default)
    {
        var categorias = await _categorias.ListAsync(ct);

        return categorias
            .Where(c => c.Activa)
            .OrderBy(c => c.Nombre)
            .Select(Map)
            .ToList();
    }

    public async Task<CategoriaDto> GetByIdAsync(Guid id, CancellationToken ct = default)
        => Map(await ObtenerActivaAsync(id, ct));

    public async Task<CategoriaDto> CreateAsync(
        CreateCategoriaRequest request,
        CancellationToken ct = default)
    {
        var nombre = NormalizarNombre(request.Nombre);

        if (await _categorias.ExistsNombreAsync(nombre, null, ct))
        {
            throw new ConflictException($"Ya existe una categoría activa con el nombre '{nombre}'.");
        }

        var categoria = new Categoria
        {
            Nombre = nombre,
            Activa = true
        };

        await _categorias.AddAsync(categoria, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return Map(categoria);
    }

    public async Task<CategoriaDto> UpdateAsync(
        Guid id,
        UpdateCategoriaRequest request,
        CancellationToken ct = default)
    {
        var categoria = await ObtenerActivaAsync(id, ct);
        var nombre = NormalizarNombre(request.Nombre);

        if (await _categorias.ExistsNombreAsync(nombre, id, ct))
        {
            throw new ConflictException($"Ya existe otra categoría activa con el nombre '{nombre}'.");
        }

        categoria.Nombre = nombre;

        await _unitOfWork.SaveChangesAsync(ct);

        return Map(categoria);
    }

    public async Task DeactivateAsync(Guid id, CancellationToken ct = default)
    {
        var categoria = await ObtenerActivaAsync(id, ct);

        // Borrado lógico: el histórico queda intacto y la categoría deja de listarse.
        categoria.Activa = false;

        await _unitOfWork.SaveChangesAsync(ct);
    }

    private async Task<Categoria> ObtenerActivaAsync(Guid id, CancellationToken ct)
    {
        var categoria = await _categorias.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Categoría", id);

        if (!categoria.Activa)
        {
            throw new NotFoundException("Categoría", id);
        }

        return categoria;
    }

    private static string NormalizarNombre(string? nombre)
    {
        Guard.Required(nombre, "Nombre", "El nombre de la categoría es obligatorio.");

        var normalizado = nombre!.Trim();
        Guard.MaxLength(normalizado, 100, "Nombre", "El nombre no puede superar los 100 caracteres.");

        return normalizado;
    }

    private static CategoriaDto Map(Categoria categoria)
        => new(categoria.Id, categoria.Nombre, categoria.Activa);
}
