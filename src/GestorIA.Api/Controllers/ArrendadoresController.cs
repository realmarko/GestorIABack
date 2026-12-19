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
public class ArrendadoresController(GestorIADbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ArrendadorDto>>> GetAll()
    {
        var arrendadores = await db.Arrendadores
            .Include(a => a.Contratos)
            .Select(a => new ArrendadorDto(a.Id, a.Nombre, a.Email, a.Telefono, a.Contratos.Count))
            .ToListAsync();

        return arrendadores;
    }

    [HttpPost]
    [Authorize(Roles = Roles.Escritura)]
    public async Task<IActionResult> Create(ArrendadorUpsertDto dto)
    {
        var arrendador = new Arrendador { Nombre = dto.Nombre, Email = dto.Email, Telefono = dto.Telefono };
        db.Arrendadores.Add(arrendador);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { }, new { arrendador.Id });
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Escritura)]
    public async Task<IActionResult> Update(int id, ArrendadorUpsertDto dto)
    {
        var arrendador = await db.Arrendadores.FindAsync(id);
        if (arrendador is null) return NotFound();

        arrendador.Nombre = dto.Nombre;
        arrendador.Email = dto.Email;
        arrendador.Telefono = dto.Telefono;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var arrendador = await db.Arrendadores.FindAsync(id);
        if (arrendador is null) return NotFound();

        db.Arrendadores.Remove(arrendador);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
