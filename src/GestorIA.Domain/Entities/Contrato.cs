namespace GestorIA.Domain.Entities;

public class Contrato
{
    public int Id { get; set; }

    public int SucursalId { get; set; }
    public Sucursal? Sucursal { get; set; }

    public int ArrendadorId { get; set; }
    public Arrendador? Arrendador { get; set; }

    public decimal RentaMensual { get; set; }
    public DateOnly FechaInicio { get; set; }
    public DateOnly FechaFin { get; set; }
    public bool PredialAlCorriente { get; set; }
    public bool AguaAlCorriente { get; set; }
}
