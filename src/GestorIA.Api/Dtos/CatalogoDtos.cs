namespace GestorIA.Api.Dtos;

public record PermisoDto(
    int Id,
    string Sucursal,
    string Municipio,
    string TipoTramite,
    string? NumeroFolio,
    DateOnly? FechaEmision,
    DateOnly? FechaVencimiento,
    string Estado,
    string? Gestor
);

public record GestorDto(
    int Id,
    string Nombre,
    string? Email,
    string? Telefono,
    bool Verificado,
    int PermisosAsignados
);

public record ArrendadorDto(
    int Id,
    string Nombre,
    string? Email,
    string? Telefono,
    int ContratosActivos
);

public record ContratoDto(
    int Id,
    string Sucursal,
    string Arrendador,
    decimal RentaMensual,
    DateOnly FechaInicio,
    DateOnly FechaFin,
    bool PredialAlCorriente,
    bool AguaAlCorriente
);

public record TipoTramiteDto(
    int Id,
    string Nombre,
    string? Descripcion,
    int VigenciaMeses,
    int PermisosAsociados
);
