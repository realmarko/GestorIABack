using GestorIA.Domain.Entities;
using GestorIA.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace GestorIA.Infrastructure.Data;

// Datos de ejemplo para desarrollo. Sustituir por datos reales antes de producción.
public static class DbSeeder
{
    public static void Seed(GestorIADbContext db)
    {
        SeedUsuarios(db);

        if (db.Estados.Any()) return;

        var puebla = new Estado { Nombre = "Puebla", Clave = "PUE" };
        var jalisco = new Estado { Nombre = "Jalisco", Clave = "JAL" };
        var cdmx = new Estado { Nombre = "Ciudad de México", Clave = "CDMX" };
        db.Estados.AddRange(puebla, jalisco, cdmx);

        var municipioPuebla = new Municipio { Nombre = "Puebla", Estado = puebla };
        var sanPedro = new Municipio { Nombre = "San Pedro Cholula", Estado = puebla };
        var guadalajara = new Municipio { Nombre = "Guadalajara", Estado = jalisco };
        var zapopan = new Municipio { Nombre = "Zapopan", Estado = jalisco };
        var benitoJuarez = new Municipio { Nombre = "Benito Juárez", Estado = cdmx };
        db.Municipios.AddRange(municipioPuebla, sanPedro, guadalajara, zapopan, benitoJuarez);

        var permisoFuncionamiento = new TipoTramite { Nombre = "Permiso de Funcionamiento", VigenciaMeses = 24 };
        var licenciaSanitaria = new TipoTramite { Nombre = "Licencia Sanitaria", VigenciaMeses = 12 };
        var licenciaUsoSuelo = new TipoTramite { Nombre = "Licencia de Uso de Suelo", VigenciaMeses = 36 };
        db.TiposTramite.AddRange(permisoFuncionamiento, licenciaSanitaria, licenciaUsoSuelo);

        var sucursal1 = new Sucursal { Nombre = "Sucursal Centro (ejemplo)", Municipio = municipioPuebla };
        var sucursal2 = new Sucursal { Nombre = "Sucursal Plaza (ejemplo)", Municipio = sanPedro };
        var sucursal3 = new Sucursal { Nombre = "Sucursal Chapultepec (ejemplo)", Municipio = guadalajara };
        var sucursal4 = new Sucursal { Nombre = "Sucursal Andares (ejemplo)", Municipio = zapopan };
        var sucursal5 = new Sucursal { Nombre = "Sucursal Insurgentes (ejemplo)", Municipio = benitoJuarez };
        db.Sucursales.AddRange(sucursal1, sucursal2, sucursal3, sucursal4, sucursal5);

        var gestor1 = new Gestor { Nombre = "Gestor de ejemplo 1", Email = "gestor1.ejemplo@example.com", Telefono = "222-000-0001", Verificado = true };
        var gestor2 = new Gestor { Nombre = "Gestor de ejemplo 2", Email = "gestor2.ejemplo@example.com", Telefono = "222-000-0002", Verificado = false };
        db.Gestores.AddRange(gestor1, gestor2);

        db.Permisos.AddRange(
            new Permiso
            {
                Sucursal = sucursal1,
                TipoTramite = permisoFuncionamiento,
                NumeroFolio = "EJ-0001",
                FechaEmision = new DateOnly(2025, 1, 15),
                FechaVencimiento = new DateOnly(2027, 1, 15),
                Estado = EstadoPermiso.EnOrden,
                Gestor = gestor1
            },
            new Permiso
            {
                Sucursal = sucursal2,
                TipoTramite = licenciaSanitaria,
                NumeroFolio = "EJ-0002",
                FechaEmision = new DateOnly(2025, 12, 10),
                FechaVencimiento = new DateOnly(2026, 12, 10),
                Estado = EstadoPermiso.PorVencer,
                Gestor = gestor1
            },
            new Permiso
            {
                Sucursal = sucursal3,
                TipoTramite = licenciaUsoSuelo,
                NumeroFolio = "EJ-0003",
                FechaEmision = new DateOnly(2022, 6, 1),
                FechaVencimiento = new DateOnly(2025, 6, 1),
                Estado = EstadoPermiso.ConRetraso,
                Gestor = gestor2
            },
            new Permiso
            {
                Sucursal = sucursal4,
                TipoTramite = permisoFuncionamiento,
                NumeroFolio = "EJ-0004",
                FechaEmision = new DateOnly(2024, 3, 20),
                FechaVencimiento = new DateOnly(2026, 3, 20),
                Estado = EstadoPermiso.ConRetraso,
                Gestor = gestor2
            },
            new Permiso
            {
                Sucursal = sucursal5,
                TipoTramite = licenciaSanitaria,
                NumeroFolio = "EJ-0005",
                FechaEmision = new DateOnly(2026, 1, 5),
                FechaVencimiento = new DateOnly(2027, 1, 5),
                Estado = EstadoPermiso.EnOrden,
                Gestor = gestor1
            }
        );

        var arrendador1 = new Arrendador { Nombre = "Arrendador de ejemplo 1", Email = "arrendador1.ejemplo@example.com", Telefono = "222-111-0001" };
        var arrendador2 = new Arrendador { Nombre = "Arrendador de ejemplo 2", Email = "arrendador2.ejemplo@example.com", Telefono = "222-111-0002" };
        db.Arrendadores.AddRange(arrendador1, arrendador2);

        db.Contratos.AddRange(
            new Contrato
            {
                Sucursal = sucursal1,
                Arrendador = arrendador1,
                RentaMensual = 45000,
                FechaInicio = new DateOnly(2024, 1, 1),
                FechaFin = new DateOnly(2029, 1, 1),
                PredialAlCorriente = true,
                AguaAlCorriente = true
            },
            new Contrato
            {
                Sucursal = sucursal3,
                Arrendador = arrendador2,
                RentaMensual = 62000,
                FechaInicio = new DateOnly(2023, 5, 1),
                FechaFin = new DateOnly(2028, 5, 1),
                PredialAlCorriente = false,
                AguaAlCorriente = true
            }
        );

        db.SaveChanges();
    }

    // Usuarios de desarrollo para probar login y roles. Cambiar contraseñas antes de producción.
    private static void SeedUsuarios(GestorIADbContext db)
    {
        if (db.Usuarios.Any()) return;

        var hasher = new PasswordHasher<Usuario>();

        var admin = new Usuario { Nombre = "Director de Expansión", Email = "admin@gestoria.local", PasswordHash = "", Rol = "Admin" };
        admin.PasswordHash = hasher.HashPassword(admin, "Admin123!");

        var gestor = new Usuario { Nombre = "Gestor de Permisos", Email = "gestor@gestoria.local", PasswordHash = "", Rol = "Gestor" };
        gestor.PasswordHash = hasher.HashPassword(gestor, "Gestor123!");

        var lector = new Usuario { Nombre = "Consulta (solo lectura)", Email = "lector@gestoria.local", PasswordHash = "", Rol = "Lector" };
        lector.PasswordHash = hasher.HashPassword(lector, "Lector123!");

        db.Usuarios.AddRange(admin, gestor, lector);
        db.SaveChanges();
    }
}
