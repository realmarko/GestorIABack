using GestorIA.Domain.Enums;

namespace GestorIA.Domain.Entities;

public class Sucursal
{
    public int Id { get; set; }
    public required string Nombre { get; set; }
    public string? Direccion { get; set; }

    public int MunicipioId { get; set; }
    public Municipio? Municipio { get; set; }

    public ICollection<Permiso> Permisos { get; set; } = new List<Permiso>();
    public ICollection<Contrato> Contratos { get; set; } = new List<Contrato>();

    public EstadoPermiso EstadoGeneral =>
        Permisos.Count == 0 ? EstadoPermiso.SinProyecto
        : Permisos.Any(p => p.Estado == EstadoPermiso.ConRetraso) ? EstadoPermiso.ConRetraso
        : Permisos.Any(p => p.Estado == EstadoPermiso.PorVencer) ? EstadoPermiso.PorVencer
        : EstadoPermiso.EnOrden;
}
