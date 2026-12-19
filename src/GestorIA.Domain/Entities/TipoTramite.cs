namespace GestorIA.Domain.Entities;

public class TipoTramite
{
    public int Id { get; set; }
    public required string Nombre { get; set; }
    public string? Descripcion { get; set; }
    public int VigenciaMeses { get; set; }
}
