namespace Core.Domain.Enums;

/// <summary>
/// Valores persistidos en <c>RegistrosAuditoria.Accion</c>.
/// Se nombran igual que en el DDL para que la conversión a texto sea directa.
/// </summary>
public enum AccionAuditoria
{
    INSERT,
    UPDATE,
    DESACTIVACION,
    CAMBIO_ESTADO
}
