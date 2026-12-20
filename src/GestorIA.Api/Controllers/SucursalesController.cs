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
public class SucursalesController(GestorIADbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<SucursalResumenDto>>> GetAll([FromQuery] string? municipio, [FromQuery] int? estadoId)
    {
        var query = db.Sucursales
            .Include(s => s.Municipio)
            .Include(s => s.Permisos)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(municipio))
        {
            query = query.Where(s => s.Municipio!.Nombre == municipio);
        }

        if (estadoId.HasValue)
        {
            query = query.Where(s => s.Municipio!.EstadoId == estadoId.Value);
        }

        var sucursales = await query.ToListAsync();

        var result = sucursales.Select(s => new SucursalResumenDto(
            s.Id,
            s.Nombre,
            s.Direccion,
            s.MunicipioId,
            s.Municipio?.Nombre ?? "",
            s.EstadoGeneral.ToString(),
            s.Permisos.Where(p => p.FechaVencimiento != null)
                .OrderBy(p => p.FechaVencimiento)
                .Select(p => p.FechaVencimiento)
                .FirstOrDefault()
        )).ToList();

        return result;
    }

    [HttpPost]
    [Authorize(Roles = Roles.Escritura)]
    public async Task<ActionResult<SucursalResumenDto>> Create(SucursalUpsertDto dto)
    {
        var municipio = await db.Municipios.FindAsync(dto.MunicipioId);
        if (municipio is null) return BadRequest(new { message = "El municipio indicado no existe." });

        var sucursal = new Sucursal { Nombre = dto.Nombre, Direccion = dto.Direccion, MunicipioId = dto.MunicipioId };
        db.Sucursales.Add(sucursal);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new { }, new SucursalResumenDto(sucursal.Id, sucursal.Nombre, sucursal.Direccion, sucursal.MunicipioId, municipio.Nombre, "SinProyecto", null));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Escritura)]
    public async Task<IActionResult> Update(int id, SucursalUpsertDto dto)
    {
        var sucursal = await db.Sucursales.FindAsync(id);
        if (sucursal is null) return NotFound();

        var municipioExiste = await db.Municipios.AnyAsync(m => m.Id == dto.MunicipioId);
        if (!municipioExiste) return BadRequest(new { message = "El municipio indicado no existe." });

        sucursal.Nombre = dto.Nombre;
        sucursal.Direccion = dto.Direccion;
        sucursal.MunicipioId = dto.MunicipioId;
        await db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var sucursal = await db.Sucursales.FindAsync(id);
        if (sucursal is null) return NotFound();

        db.Sucursales.Remove(sucursal);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
