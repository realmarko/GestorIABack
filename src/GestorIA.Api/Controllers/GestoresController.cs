using Microsoft.AspNetCore.Authorization;
using GestorIA.Api.Auth;
using GestorIA.Api.Dtos;
using GestorIA.Domain.Entities;
using GestorIA.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestorIA.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class GestoresController(GestorIADbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<GestorDto>>> GetAll()
    {
        var gestores = await db.Gestores
            .Include(g => g.Permisos)
            .Select(g => new GestorDto(g.Id, g.Nombre, g.Email, g.Telefono, g.Verificado, g.Permisos.Count))
            .ToListAsync();

        return gestores;
    }

    [HttpPost]
    [Authorize(Roles = Roles.Escritura)]
    public async Task<IActionResult> Create(GestorUpsertDto dto)
    {
        var gestor = new Gestor { Nombre = dto.Nombre, Email = dto.Email, Telefono = dto.Telefono, Verificado = dto.Verificado };
        db.Gestores.Add(gestor);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { }, new { gestor.Id });
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Escritura)]
    public async Task<IActionResult> Update(int id, GestorUpsertDto dto)
    {
        var gestor = await db.Gestores.FindAsync(id);
        if (gestor is null) return NotFound();

        gestor.Nombre = dto.Nombre;
        gestor.Email = dto.Email;
        gestor.Telefono = dto.Telefono;
        gestor.Verificado = dto.Verificado;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var gestor = await db.Gestores.FindAsync(id);
        if (gestor is null) return NotFound();

        db.Gestores.Remove(gestor);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
