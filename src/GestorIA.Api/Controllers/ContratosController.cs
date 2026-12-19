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
public class ContratosController(GestorIADbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ContratoDto>>> GetAll()
    {
        var contratos = await db.Contratos
            .Include(c => c.Sucursal)
            .Include(c => c.Arrendador)
            .Select(c => new ContratoDto(
                c.Id,
                c.Sucursal!.Nombre,
                c.Arrendador!.Nombre,
                c.RentaMensual,
                c.FechaInicio,
                c.FechaFin,
                c.PredialAlCorriente,
                c.AguaAlCorriente
            ))
            .ToListAsync();

        return contratos;
    }

    [HttpPost]
    [Authorize(Roles = Roles.Escritura)]
    public async Task<IActionResult> Create(ContratoUpsertDto dto)
    {
        var error = await ValidarRelaciones(dto);
        if (error is not null) return BadRequest(new { message = error });

        var contrato = new Contrato
        {
            SucursalId = dto.SucursalId,
            ArrendadorId = dto.ArrendadorId,
            RentaMensual = dto.RentaMensual,
            FechaInicio = dto.FechaInicio,
            FechaFin = dto.FechaFin,
            PredialAlCorriente = dto.PredialAlCorriente,
            AguaAlCorriente = dto.AguaAlCorriente
        };
        db.Contratos.Add(contrato);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new { }, new { contrato.Id });
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Escritura)]
    public async Task<IActionResult> Update(int id, ContratoUpsertDto dto)
    {
        var contrato = await db.Contratos.FindAsync(id);
        if (contrato is null) return NotFound();

        var error = await ValidarRelaciones(dto);
        if (error is not null) return BadRequest(new { message = error });

        contrato.SucursalId = dto.SucursalId;
        contrato.ArrendadorId = dto.ArrendadorId;
        contrato.RentaMensual = dto.RentaMensual;
        contrato.FechaInicio = dto.FechaInicio;
        contrato.FechaFin = dto.FechaFin;
        contrato.PredialAlCorriente = dto.PredialAlCorriente;
        contrato.AguaAlCorriente = dto.AguaAlCorriente;
        await db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var contrato = await db.Contratos.FindAsync(id);
        if (contrato is null) return NotFound();

        db.Contratos.Remove(contrato);
        await db.SaveChangesAsync();
        return NoContent();
    }

    private async Task<string?> ValidarRelaciones(ContratoUpsertDto dto)
    {
        if (!await db.Sucursales.AnyAsync(s => s.Id == dto.SucursalId))
            return "La sucursal indicada no existe.";

        if (!await db.Arrendadores.AnyAsync(a => a.Id == dto.ArrendadorId))
            return "El arrendador indicado no existe.";

        if (dto.FechaFin <= dto.FechaInicio)
            return "La fecha de fin debe ser posterior a la fecha de inicio.";

        return null;
    }
}
