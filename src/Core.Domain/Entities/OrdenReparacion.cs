using Core.Domain.Common;
using Core.Domain.Enums;
using Core.Domain.Exceptions;

namespace Core.Domain.Entities;

public class OrdenReparacion : BaseEntity
{
    private static readonly IReadOnlyDictionary<EstadoOrden, EstadoOrden[]> TransicionesPermitidas =
        new Dictionary<EstadoOrden, EstadoOrden[]>
        {
            [EstadoOrden.Recibido] = [EstadoOrden.EnDiagnostico, EstadoOrden.Anulada],
            [EstadoOrden.EnDiagnostico] = [EstadoOrden.Diagnosticado, EstadoOrden.Anulada],
            [EstadoOrden.Diagnosticado] = [EstadoOrden.PendienteAprobacion, EstadoOrden.Anulada],
            [EstadoOrden.PendienteAprobacion] = [EstadoOrden.EnReparacion, EstadoOrden.Anulada],
            [EstadoOrden.EnReparacion] = [EstadoOrden.EnPruebas, EstadoOrden.Anulada],
            [EstadoOrden.EnPruebas] = [EstadoOrden.ListoParaEntrega, EstadoOrden.EnReparacion, EstadoOrden.Anulada],
            [EstadoOrden.ListoParaEntrega] = [EstadoOrden.Entregado, EstadoOrden.Anulada],
            [EstadoOrden.Entregado] = [],
            [EstadoOrden.Anulada] = []
        };

    public string NumeroOrden { get; set; } = string.Empty;

    public Guid TransformadorId { get; set; }

    public Guid ClienteId { get; set; }

    public Guid TecnicoId { get; set; }

    public DateTime FechaRecepcion { get; set; } = DateTime.UtcNow;

    public DateTime? FechaEntrega { get; set; }

    public string MotivoIngreso { get; set; } = string.Empty;

    public string? Diagnostico { get; set; }

    public EstadoOrden Estado { get; set; } = EstadoOrden.Recibido;

    public decimal? CostoEstimadoUsd { get; set; }

    public decimal CostoRealUsd { get; set; }

    public string? PersonaRetira { get; set; }

    public string? DocumentoPersonaRetira { get; set; }

    public string? ObservacionesEntrega { get; set; }

    public string? MotivoAnulacion { get; set; }

    public Transformador Transformador { get; set; } = null!;

    public Cliente Cliente { get; set; } = null!;

    public Usuario Tecnico { get; set; } = null!;

    public ICollection<ConsumoMaterial> Consumos { get; set; } = new List<ConsumoMaterial>();

    public bool EsActiva => Estado is not EstadoOrden.Entregado and not EstadoOrden.Anulada;

    public void Transicionar(EstadoOrden destino)
    {
        if (!TransicionesPermitidas.TryGetValue(Estado, out var permitidas) || !permitidas.Contains(destino))
        {
            throw new BusinessRuleException($"Transición inválida: {Estado} → {destino}.");
        }

        Estado = destino;
    }

    public void Anular(string motivo)
    {
        if (string.IsNullOrWhiteSpace(motivo))
        {
            throw new BusinessRuleException("El motivo de anulación es obligatorio.");
        }

        Transicionar(EstadoOrden.Anulada);
        MotivoAnulacion = motivo.Trim();
    }

    public void Entregar(string personaRetira, string documentoPersonaRetira, string? observaciones = null)
    {
        if (string.IsNullOrWhiteSpace(personaRetira))
        {
            throw new BusinessRuleException("La persona que retira es obligatoria.");
        }

        if (string.IsNullOrWhiteSpace(documentoPersonaRetira))
        {
            throw new BusinessRuleException("El documento de la persona que retira es obligatorio.");
        }

        Transicionar(EstadoOrden.Entregado);
        FechaEntrega = DateTime.UtcNow;
        PersonaRetira = personaRetira.Trim();
        DocumentoPersonaRetira = documentoPersonaRetira.Trim();
        ObservacionesEntrega = observaciones?.Trim();
    }
}
