using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GestorIA.Api.Dtos;
using GestorIA.Domain.Entities;
using GestorIA.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace GestorIA.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(GestorIADbContext db, IConfiguration config) : ControllerBase
{
    private static readonly PasswordHasher<Usuario> Hasher = new();

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        var email = request.Email.Trim().ToLower();
        var usuario = await db.Usuarios.FirstOrDefaultAsync(u => u.Email.ToLower() == email);
        if (usuario is null)
        {
            return Unauthorized(new { message = "Correo o contraseña incorrectos." });
        }

        var result = Hasher.VerifyHashedPassword(usuario, usuario.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new { message = "Correo o contraseña incorrectos." });
        }

        var token = GenerarToken(usuario);
        return new LoginResponse(token, usuario.Nombre, usuario.Email, usuario.Rol);
    }

    private string GenerarToken(Usuario usuario)
    {
        var jwtSection = config.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSection["Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, usuario.Email),
            new Claim(ClaimTypes.Name, usuario.Nombre),
            new Claim(ClaimTypes.Role, usuario.Rol)
        };

        var token = new JwtSecurityToken(
            issuer: jwtSection["Issuer"],
            audience: jwtSection["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(double.Parse(jwtSection["ExpirationMinutes"]!)),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
