namespace GestorIA.Domain.Entities;

public class Arrendador
{
    public int Id { get; set; }
    public required string Nombre { get; set; }
    public string? Email { get; set; }
    public string? Telefono { get; set; }

    public ICollection<Contrato> Contratos { get; set; } = new List<Contrato>();
}
