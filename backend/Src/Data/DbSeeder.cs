
using Microsoft.EntityFrameworkCore;
using TecnoFix.Src.Model;
using TecnoFix.Src.Utils;

namespace TecnoFix.Src.Data;

/// <summary>
/// Clase estática encargada de sembrar datos iniciales en la base de datos.
/// </summary>
public static class DbSeeder
{
    /// <summary>
    /// Siembra los datos iniciales en la base de datos si no existen.
    /// </summary>
    /// <param name="context">Contexto de acceso a la base de datos.</param>
    /// <param name="seedTestUsers">Indica si se deben crear las cuentas de prueba.</param>
    public static async Task SeedAsync(
        TecnoFixDbContext context,
        bool seedTestUsers)
    {
        if (!await context.Roles.AnyAsync())
        {
            context.Roles.AddRange(
                new Role { Name = "Administrador" },
                new Role { Name = "Cliente" },
                new Role { Name = "Tecnico" }
            );

            await context.SaveChangesAsync();
        }

        var adminEmail = "admin@tecnofix.cl";

        var exists = await context.Users.AnyAsync(
            user => user.Email == adminEmail);

        if (!exists)
        {
            var adminRole = await context.Roles.FirstAsync(
                role => role.Name == "Administrador");

            context.Users.Add(new User
            {
                Name = "Admin",
                Email = adminEmail,
                Rut = "202117627",
                PhoneNumber = "000000000",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123"),
                RoleId = adminRole.Id
            });

            await context.SaveChangesAsync();
        }

        // Tipos de equipo iniciales.
        if (!await context.EquipmentTypes.AnyAsync())
        {
            context.EquipmentTypes.AddRange(
                new EquipmentType { Name = "Notebook" },
                new EquipmentType { Name = "Computador de escritorio" },
                new EquipmentType { Name = "Teléfono celular" },
                new EquipmentType { Name = "Tablet" },
                new EquipmentType { Name = "Impresora" }
            );

            await context.SaveChangesAsync();
        }

        // Especialidades iniciales de los técnicos.
        if (!await context.Specialties.AnyAsync())
        {
            context.Specialties.AddRange(
                TechnicianSpecialties.All.Select(
                    name => new Specialty { Name = name })
            );

            await context.SaveChangesAsync();
        }

        // Las cuentas de prueba solo se crean en desarrollo.
        if (seedTestUsers)
        {
            await SeedTestUsersAsync(context);
        }
    }

    /// <summary>
    /// Crea las cuentas de prueba si todavía no existen.
    /// </summary>
    private static async Task SeedTestUsersAsync(TecnoFixDbContext context)
    {
        var technicianRole = await context.Roles.FirstAsync(role => role.Name == "Tecnico");

        var clientRole = await context.Roles.FirstAsync(role => role.Name == "Cliente");

        // Cuenta de prueba para técnico.
        const string technicianEmail = "tecnicoprueba@tecnofix.cl";

        var technicianExists = await context.Users.AnyAsync(
            user => user.Email.ToLower() == technicianEmail);

        if (!technicianExists)
        {
            context.Users.Add(new User
            {
                Name = "TecnicoPrueba",
                Email = technicianEmail,
                Specialty = "Computadores y notebooks",
                IsEnabled = true,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Tecnico123"),
                RoleId = technicianRole.Id
            });
        }

        // Cuenta de prueba para cliente.
        const string clientEmail = "clienteprueba@tecnofix.cl";
        const string clientRut = "400169977";

        var clientExists = await context.Users.AnyAsync(
            user => user.Email.ToLower() == clientEmail ||
                    user.Rut == clientRut);

        if (!clientExists)
        {
            context.Users.Add(new User
            {
                Name = "ClientePrueba",
                Email = clientEmail,
                Rut = clientRut,
                PhoneNumber = "912345678",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Cliente123"),
                RoleId = clientRole.Id
            });
        }

        await context.SaveChangesAsync();
    }
}
