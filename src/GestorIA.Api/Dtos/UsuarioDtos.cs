namespace GestorIA.Api.Dtos;

public record UsuarioDto(int Id, string Nombre, string Email, string Rol);

public record UsuarioCreateDto(string Nombre, string Email, string Password, string Rol);

public record UsuarioUpdateDto(string Nombre, string Rol, string? NuevaPassword);
