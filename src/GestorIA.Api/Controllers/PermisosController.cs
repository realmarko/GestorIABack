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
public class PermisosController(GestorIADbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<PermisoDto>>> GetAll([FromQuery] string? estado)
    {
        var query = db.Permisos
            .Include(p => p.Sucursal!).ThenInclude(s => s.Municipio)
            .Include(p => p.TipoTramite)
            .Include(p => p.Gestor)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(estado))
        {
            query = query.Where(p => p.Estado.ToString() == estado);
        }

        var permisos = await query
            .OrderBy(p => p.FechaVencimiento)
            .Select(p => new PermisoDto(
                p.Id,
                p.Sucursal!.Nombre,
                p.Sucursal.Municipio!.Nombre,
                p.TipoTramite!.Nombre,
                p.NumeroFolio,
                p.FechaEmision,
                p.FechaVencimiento,
                p.Estado.ToString(),
                p.Gestor != null ? p.Gestor.Nombre : null
            ))
            .ToListAsync();

        return permisos;
    }

    [HttpPost]
    [Authorize(Roles = Roles.Escritura)]
    public async Task<IActionResult> Create(PermisoUpsertDto dto)
    {
        var error = await ValidarRelaciones(dto);
        if (error is not null) return BadRequest(new { message = error });

        var permiso = new Permiso
        {
            SucursalId = dto.SucursalId,
            TipoTramiteId = dto.TipoTramiteId,
            NumeroFolio = dto.NumeroFolio,
            FechaEmision = dto.FechaEmision,
            FechaVencimiento = dto.FechaVencimiento,
            Estado = dto.Estado,
            GestorId = dto.GestorId
        };
        db.Permisos.Add(permiso);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new { }, new { permiso.Id });
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Escritura)]
    public async Task<IActionResult> Update(int id, PermisoUpsertDto dto)
    {
        var permiso = await db.Permisos.FindAsync(id);
        if (permiso is null) return NotFound();

        var error = await ValidarRelaciones(dto);
        if (error is not null) return BadRequest(new { message = error });

        permiso.SucursalId = dto.SucursalId;
        permiso.TipoTramiteId = dto.TipoTramiteId;
        permiso.NumeroFolio = dto.NumeroFolio;
        permiso.FechaEmision = dto.FechaEmision;
        permiso.FechaVencimiento = dto.FechaVencimiento;
        permiso.Estado = dto.Estado;
        permiso.GestorId = dto.GestorId;
        await db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var permiso = await db.Permisos.FindAsync(id);
        if (permiso is null) return NotFound();

        db.Permisos.Remove(permiso);
        await db.SaveChangesAsync();
        return NoContent();
    }

    private async Task<string?> ValidarRelaciones(PermisoUpsertDto dto)
    {
        if (!await db.Sucursales.AnyAsync(s => s.Id == dto.SucursalId))
            return "La sucursal indicada no existe.";

        if (!await db.TiposTramite.AnyAsync(t => t.Id == dto.TipoTramiteId))
            return "El tipo de trámite indicado no existe.";

        if (dto.GestorId is not null && !await db.Gestores.AnyAsync(g => g.Id == dto.GestorId))
            return "El gestor indicado no existe.";

        return null;
    }
}
