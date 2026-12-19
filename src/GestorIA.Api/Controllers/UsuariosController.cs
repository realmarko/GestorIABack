using System.Security.Claims;
using GestorIA.Api.Auth;
using GestorIA.Api.Dtos;
using GestorIA.Domain.Entities;
using GestorIA.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestorIA.Api.Controllers;

[ApiController]
[Authorize(Roles = Roles.Admin)]
[Route("api/[controller]")]
public class UsuariosController(GestorIADbContext db) : ControllerBase
{
    private static readonly PasswordHasher<Usuario> Hasher = new();
    private static readonly string[] RolesValidos = [Roles.Admin, Roles.Gestor, Roles.Lector];

    [HttpGet]
    public async Task<ActionResult<List<UsuarioDto>>> GetAll()
    {
        return await db.Usuarios
            .OrderBy(u => u.Nombre)
            .Select(u => new UsuarioDto(u.Id, u.Nombre, u.Email, u.Rol))
            .ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<UsuarioDto>> Create(UsuarioCreateDto dto)
    {
        if (!RolesValidos.Contains(dto.Rol))
            return BadRequest(new { message = "Rol inválido." });

        var email = dto.Email.Trim().ToLower();
        if (await db.Usuarios.AnyAsync(u => u.Email.ToLower() == email))
            return BadRequest(new { message = "Ya existe un usuario con ese correo." });

        var usuario = new Usuario { Nombre = dto.Nombre, Email = email, PasswordHash = "", Rol = dto.Rol };
        usuario.PasswordHash = Hasher.HashPassword(usuario, dto.Password);

        db.Usuarios.Add(usuario);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new { }, new UsuarioDto(usuario.Id, usuario.Nombre, usuario.Email, usuario.Rol));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UsuarioUpdateDto dto)
    {
        if (!RolesValidos.Contains(dto.Rol))
            return BadRequest(new { message = "Rol inválido." });

        var usuario = await db.Usuarios.FindAsync(id);
        if (usuario is null) return NotFound();

        var idActual = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (idActual == id.ToString() && dto.Rol != Roles.Admin)
            return BadRequest(new { message = "No puedes quitarte a ti mismo el rol de Admin." });

        usuario.Nombre = dto.Nombre;
        usuario.Rol = dto.Rol;

        if (!string.IsNullOrWhiteSpace(dto.NuevaPassword))
        {
            usuario.PasswordHash = Hasher.HashPassword(usuario, dto.NuevaPassword);
        }

        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var idActual = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (idActual == id.ToString())
            return BadRequest(new { message = "No puedes eliminar tu propia cuenta." });

        var usuario = await db.Usuarios.FindAsync(id);
        if (usuario is null) return NotFound();

        db.Usuarios.Remove(usuario);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
