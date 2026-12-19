using GestorIA.Domain.Enums;

namespace GestorIA.Domain.Entities;

public class Permiso
{
    public int Id { get; set; }

    public int SucursalId { get; set; }
    public Sucursal? Sucursal { get; set; }

    public int TipoTramiteId { get; set; }
    public TipoTramite? TipoTramite { get; set; }

    public string? NumeroFolio { get; set; }
    public DateOnly? FechaEmision { get; set; }
    public DateOnly? FechaVencimiento { get; set; }
    public EstadoPermiso Estado { get; set; }

    public int? GestorId { get; set; }
    public Gestor? Gestor { get; set; }
}
