namespace GestorIA.Api.Dtos;

public record MunicipioLookupDto(int Id, string Nombre, string Estado);

public record TipoTramiteLookupDto(int Id, string Nombre);

public record SucursalLookupDto(int Id, string Nombre);

public record ArrendadorLookupDto(int Id, string Nombre);

public record GestorLookupDto(int Id, string Nombre);
