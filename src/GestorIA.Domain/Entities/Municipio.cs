namespace GestorIA.Domain.Entities;

public class Municipio
{
    public int Id { get; set; }
    public required string Nombre { get; set; }

    public int EstadoId { get; set; }
    public Estado? Estado { get; set; }

    public ICollection<Sucursal> Sucursales { get; set; } = new List<Sucursal>();
}
