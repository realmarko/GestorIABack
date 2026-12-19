namespace GestorIA.Domain.Entities;

public class Estado
{
    public int Id { get; set; }
    public required string Nombre { get; set; }
    public required string Clave { get; set; }

    public ICollection<Municipio> Municipios { get; set; } = new List<Municipio>();
}
