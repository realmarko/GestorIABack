namespace GestorIA.Api.Dtos;

public record ResumenNacionalDto(
    int SucursalesTotales,
    int PermisosVigentes,
    double PorcentajeVigentes,
    int PorVencer,
    double PorcentajePorVencer,
    int ConRetraso,
    double PorcentajeConRetraso
);

public record EstadoMapaDto(
    int EstadoId,
    string Nombre,
    string Clave,
    int SucursalesTotales,
    int Vigentes,
    int PorVencer,
    int ConRetraso
);

public record SucursalResumenDto(
    int Id,
    string Nombre,
    string? Direccion,
    int MunicipioId,
    string Municipio,
    string EstadoPermiso,
    DateOnly? ProximoVencimiento
);
