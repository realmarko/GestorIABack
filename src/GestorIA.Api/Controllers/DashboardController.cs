using Microsoft.AspNetCore.Authorization;
using GestorIA.Api.Dtos;
using GestorIA.Domain.Enums;
using GestorIA.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestorIA.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class DashboardController(GestorIADbContext db) : ControllerBase
{
    [HttpGet("resumen")]
    public async Task<ActionResult<ResumenNacionalDto>> GetResumen()
    {
        var sucursalesTotales = await db.Sucursales.CountAsync();
        var permisos = await db.Permisos.ToListAsync();

        var vigentes = permisos.Count(p => p.Estado == EstadoPermiso.EnOrden);
        var porVencer = permisos.Count(p => p.Estado == EstadoPermiso.PorVencer);
        var conRetraso = permisos.Count(p => p.Estado == EstadoPermiso.ConRetraso);
        var total = permisos.Count == 0 ? 1 : permisos.Count;

        return new ResumenNacionalDto(
            sucursalesTotales,
            vigentes,
            Math.Round(100.0 * vigentes / total, 0),
            porVencer,
            Math.Round(100.0 * porVencer / total, 0),
            conRetraso,
            Math.Round(100.0 * conRetraso / total, 0)
        );
    }

    [HttpGet("por-estado")]
    public async Task<ActionResult<List<EstadoMapaDto>>> GetPorEstado()
    {
        var data = await db.Estados
            .Select(e => new EstadoMapaDto(
                e.Id,
                e.Nombre,
                e.Clave,
                e.Municipios.SelectMany(m => m.Sucursales).Count(),
                e.Municipios.SelectMany(m => m.Sucursales).SelectMany(s => s.Permisos).Count(p => p.Estado == EstadoPermiso.EnOrden),
                e.Municipios.SelectMany(m => m.Sucursales).SelectMany(s => s.Permisos).Count(p => p.Estado == EstadoPermiso.PorVencer),
                e.Municipios.SelectMany(m => m.Sucursales).SelectMany(s => s.Permisos).Count(p => p.Estado == EstadoPermiso.ConRetraso)
            ))
            .ToListAsync();

        return data;
    }
}
