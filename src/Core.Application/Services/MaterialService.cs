using Core.Application.Abstractions;
using Core.Application.Abstractions.Repositories;
using Core.Application.Common;
using Core.Application.Dtos;
using Core.Domain.Entities;
using Core.Domain.Enums;
using Core.Domain.Exceptions;

namespace Core.Application.Services;

public interface IMaterialService
{
    Task<IReadOnlyList<MaterialDto>> ListAsync(CancellationToken ct = default);

    Task<MaterialDto> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<MaterialDto> CreateAsync(CreateMaterialRequest request, CancellationToken ct = default);

    Task<MaterialDto> UpdateAsync(Guid id, UpdateMaterialRequest request, CancellationToken ct = default);

    Task DeactivateAsync(Guid id, CancellationToken ct = default);
}

public sealed class MaterialService : IMaterialService
{
    private readonly IMaterialRepository _materiales;
    private readonly ICategoriaRepository _categorias;
    private readonly IUnitOfWork _unitOfWork;

    public MaterialService(
        IMaterialRepository materiales,
        ICategoriaRepository categorias,
        IUnitOfWork unitOfWork)
    {
        _materiales = materiales;
        _categorias = categorias;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<MaterialDto>> ListAsync(CancellationToken ct = default)
    {
        var materiales = await _materiales.ListAsync(ct);

        return materiales
            .Where(m => !m.IsDeleted)
            .OrderBy(m => m.Nombre)
            .Select(Map)
            .ToList();
    }

    public async Task<MaterialDto> GetByIdAsync(Guid id, CancellationToken ct = default)
        => Map(await ObtenerActivoAsync(id, ct));

    public async Task<MaterialDto> CreateAsync(
        CreateMaterialRequest request,
        CancellationToken ct = default)
    {
        var sku = NormalizarSku(request.Sku);
        var nombre = NormalizarNombre(request.Nombre);
        ValidarDatos(
            request.UnidadMedida,
            request.CostoUnitarioUsd,
            request.StockMinimo,
            request.NivelPrecaucion,
            request.StockMaximo);

        Guard.NotEmpty(request.CategoriaId, "CategoriaId", "La categoría es obligatoria.");
        await ObtenerCategoriaActivaAsync(request.CategoriaId, ct);

        if (await _materiales.ExistsSkuAsync(sku, null, ct))
        {
            throw new ConflictException($"Ya existe un material activo con el SKU '{sku}'.");
        }

        var material = new Material
        {
            Sku = sku,
            Nombre = nombre,
            CategoriaId = request.CategoriaId,
            UnidadMedida = request.UnidadMedida,
            CostoUnitarioUsd = request.CostoUnitarioUsd,
            StockActual = 0m,
            StockMinimo = request.StockMinimo,
            NivelPrecaucion = request.NivelPrecaucion,
            StockMaximo = request.StockMaximo
        };

        await _materiales.AddAsync(material, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return Map(material);
    }

    public async Task<MaterialDto> UpdateAsync(
        Guid id,
        UpdateMaterialRequest request,
        CancellationToken ct = default)
    {
        var material = await ObtenerActivoAsync(id, ct);

        var sku = NormalizarSku(request.Sku);
        var nombre = NormalizarNombre(request.Nombre);
        ValidarDatos(
            request.UnidadMedida,
            request.CostoUnitarioUsd,
            request.StockMinimo,
            request.NivelPrecaucion,
            request.StockMaximo);

        Guard.NotEmpty(request.CategoriaId, "CategoriaId", "La categoría es obligatoria.");
        await ObtenerCategoriaActivaAsync(request.CategoriaId, ct);

        if (await _materiales.ExistsSkuAsync(sku, id, ct))
        {
            throw new ConflictException($"Ya existe otro material activo con el SKU '{sku}'.");
        }

        // StockActual no se modifica aquí: solo cambia por movimientos de inventario.
        material.Sku = sku;
        material.Nombre = nombre;
        material.CategoriaId = request.CategoriaId;
        material.UnidadMedida = request.UnidadMedida;
        material.CostoUnitarioUsd = request.CostoUnitarioUsd;
        material.StockMinimo = request.StockMinimo;
        material.NivelPrecaucion = request.NivelPrecaucion;
        material.StockMaximo = request.StockMaximo;

        await _unitOfWork.SaveChangesAsync(ct);

        return Map(material);
    }

    public async Task DeactivateAsync(Guid id, CancellationToken ct = default)
    {
        var material = await ObtenerActivoAsync(id, ct);

        // Se desactiva en lugar de borrar: el Kardex y los consumos históricos lo referencian.
        material.IsDeleted = true;

        await _unitOfWork.SaveChangesAsync(ct);
    }

    private async Task<Material> ObtenerActivoAsync(Guid id, CancellationToken ct)
    {
        var material = await _materiales.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Material", id);

        if (material.IsDeleted)
        {
            throw new NotFoundException("Material", id);
        }

        return material;
    }

    private async Task<Categoria> ObtenerCategoriaActivaAsync(Guid categoriaId, CancellationToken ct)
    {
        var categoria = await _categorias.GetByIdAsync(categoriaId, ct)
            ?? throw new NotFoundException("Categoría", categoriaId);

        if (categoria.IsDeleted)
        {
            throw new NotFoundException("Categoría", categoriaId);
        }

        return categoria;
    }

    private static string NormalizarSku(string? sku)
    {
        Guard.Required(sku, "Sku", "El SKU es obligatorio.");

        var normalizado = sku!.Trim();
        Guard.MaxLength(normalizado, 40, "Sku", "El SKU no puede superar los 40 caracteres.");

        return normalizado;
    }

    private static string NormalizarNombre(string? nombre)
    {
        Guard.Required(nombre, "Nombre", "El nombre del material es obligatorio.");

        var normalizado = nombre!.Trim();
        Guard.MaxLength(normalizado, 200, "Nombre", "El nombre no puede superar los 200 caracteres.");

        return normalizado;
    }

    private static void ValidarDatos(
        UnidadMedida unidadMedida,
        decimal costoUnitarioUsd,
        decimal stockMinimo,
        decimal? nivelPrecaucion,
        decimal? stockMaximo)
    {
        Guard.Defined(unidadMedida, "UnidadMedida", "La unidad de medida no es válida.");
        Guard.NotNegative(costoUnitarioUsd, "CostoUnitarioUsd", "El costo unitario no puede ser negativo.");
        Guard.NotNegative(stockMinimo, "StockMinimo", "El stock mínimo no puede ser negativo.");

        if (nivelPrecaucion.HasValue)
        {
            Guard.NotNegative(
                nivelPrecaucion.Value,
                "NivelPrecaucion",
                "El nivel de precaución no puede ser negativo.");

            if (nivelPrecaucion.Value >= stockMinimo)
            {
                throw new ValidationException(
                    "NivelPrecaucion",
                    "El nivel de precaución debe ser menor que el stock mínimo.");
            }
        }

        if (stockMaximo.HasValue)
        {
            Guard.NotNegative(
                stockMaximo.Value,
                "StockMaximo",
                "El stock máximo no puede ser negativo.");

            if (stockMaximo.Value <= stockMinimo)
            {
                throw new ValidationException(
                    "StockMaximo",
                    "El stock máximo debe ser mayor que el stock mínimo.");
            }
        }
    }

    private static MaterialDto Map(Material material) => new(
        material.Id,
        material.Sku,
        material.Nombre,
        material.CategoriaId,
        material.UnidadMedida,
        material.CostoUnitarioUsd,
        material.StockActual,
        material.StockMinimo,
        material.NivelPrecaucion,
        material.StockMaximo,
        material.IsDeleted);
}
