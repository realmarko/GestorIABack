using GestorIA.Api.Dtos;
using GestorIA.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestorIA.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/catalogos")]
public class CatalogosController(GestorIADbContext db) : ControllerBase
{
    [HttpGet("municipios")]
    public async Task<ActionResult<List<MunicipioLookupDto>>> GetMunicipios()
    {
        return await db.Municipios
            .Include(m => m.Estado)
            .OrderBy(m => m.Nombre)
            .Select(m => new MunicipioLookupDto(m.Id, m.Nombre, m.Estado!.Nombre))
            .ToListAsync();
    }

    [HttpGet("tipos-tramite")]
    public async Task<ActionResult<List<TipoTramiteLookupDto>>> GetTiposTramite()
    {
        return await db.TiposTramite
            .OrderBy(t => t.Nombre)
            .Select(t => new TipoTramiteLookupDto(t.Id, t.Nombre))
            .ToListAsync();
    }

    [HttpGet("sucursales")]
    public async Task<ActionResult<List<SucursalLookupDto>>> GetSucursales()
    {
        return await db.Sucursales
            .OrderBy(s => s.Nombre)
            .Select(s => new SucursalLookupDto(s.Id, s.Nombre))
            .ToListAsync();
    }

    [HttpGet("arrendadores")]
    public async Task<ActionResult<List<ArrendadorLookupDto>>> GetArrendadores()
    {
        return await db.Arrendadores
            .OrderBy(a => a.Nombre)
            .Select(a => new ArrendadorLookupDto(a.Id, a.Nombre))
            .ToListAsync();
    }

    [HttpGet("gestores")]
    public async Task<ActionResult<List<GestorLookupDto>>> GetGestores()
    {
        return await db.Gestores
            .OrderBy(g => g.Nombre)
            .Select(g => new GestorLookupDto(g.Id, g.Nombre))
            .ToListAsync();
    }
}
