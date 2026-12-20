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
public class TiposTramiteController(GestorIADbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<TipoTramiteDto>>> GetAll()
    {
        var tipos = await db.TiposTramite
            .OrderBy(t => t.Nombre)
            .Select(t => new TipoTramiteDto(
                t.Id,
                t.Nombre,
                t.Descripcion,
                t.VigenciaMeses,
                db.Permisos.Count(p => p.TipoTramiteId == t.Id)
            ))
            .ToListAsync();

        return tipos;
    }

    [HttpPost]
    [Authorize(Roles = Roles.Escritura)]
    public async Task<IActionResult> Create(TipoTramiteUpsertDto dto)
    {
        var tipo = new TipoTramite
        {
            Nombre = dto.Nombre,
            Descripcion = dto.Descripcion,
            VigenciaMeses = dto.VigenciaMeses
        };
        db.TiposTramite.Add(tipo);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new { }, new { tipo.Id });
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Escritura)]
    public async Task<IActionResult> Update(int id, TipoTramiteUpsertDto dto)
    {
        var tipo = await db.TiposTramite.FindAsync(id);
        if (tipo is null) return NotFound();

        tipo.Nombre = dto.Nombre;
        tipo.Descripcion = dto.Descripcion;
        tipo.VigenciaMeses = dto.VigenciaMeses;
        await db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var tipo = await db.TiposTramite.FindAsync(id);
        if (tipo is null) return NotFound();

        var enUso = await db.Permisos.AnyAsync(p => p.TipoTramiteId == id);
        if (enUso)
            return BadRequest(new { message = "No se puede eliminar: hay permisos registrados con este tipo de trámite." });

        db.TiposTramite.Remove(tipo);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
