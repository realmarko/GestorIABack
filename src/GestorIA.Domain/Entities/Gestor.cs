namespace GestorIA.Domain.Entities;

public class Gestor
{
    public int Id { get; set; }
    public required string Nombre { get; set; }
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public bool Verificado { get; set; }

    public ICollection<Permiso> Permisos { get; set; } = new List<Permiso>();
}
