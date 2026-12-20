using GestorIA.Domain.Enums;

namespace GestorIA.Api.Dtos;

public record SucursalUpsertDto(string Nombre, string? Direccion, int MunicipioId);

public record PermisoUpsertDto(
    int SucursalId,
    int TipoTramiteId,
    string? NumeroFolio,
    DateOnly? FechaEmision,
    DateOnly? FechaVencimiento,
    EstadoPermiso Estado,
    int? GestorId
);

public record ArrendadorUpsertDto(string Nombre, string? Email, string? Telefono);

public record ContratoUpsertDto(
    int SucursalId,
    int ArrendadorId,
    decimal RentaMensual,
    DateOnly FechaInicio,
    DateOnly FechaFin,
    bool PredialAlCorriente,
    bool AguaAlCorriente
);

public record GestorUpsertDto(string Nombre, string? Email, string? Telefono, bool Verificado);

public record TipoTramiteUpsertDto(string Nombre, string? Descripcion, int VigenciaMeses);
