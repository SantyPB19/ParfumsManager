
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ParfumsManager.Infrastructure.Data;
using ParfumsManager.Infrastructure.Identity;

const string usuarioCorreo =
    "aislamiento.parfums.20261124153121@example.com";

const string userSecretsId =
    "2194366e-a6b0-4dec-aab4-62465f88ea33";

Console.WriteLine("======================================");
Console.WriteLine(" PARFUMS MANAGER - RESTABLECER CLAVE");
Console.WriteLine("======================================");
Console.WriteLine();

try
{
    var configuration = new ConfigurationBuilder()
        .AddUserSecrets(userSecretsId)
        .Build();

    var connectionString =
        configuration.GetConnectionString("DefaultConnection");

    if (string.IsNullOrWhiteSpace(connectionString))
    {
        throw new InvalidOperationException(
            "No se encontró DefaultConnection en los User Secrets."
        );
    }

    var services = new ServiceCollection();

    services.AddDataProtection();

    services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(connectionString));

    services
        .AddIdentityCore<ApplicationUser>(options =>
        {
            options.User.RequireUniqueEmail = true;

            options.Password.RequiredLength = 8;
            options.Password.RequireDigit = true;
            options.Password.RequireUppercase = false;
            options.Password.RequireLowercase = true;
            options.Password.RequireNonAlphanumeric = false;
        })
        .AddRoles<IdentityRole<Guid>>()
        .AddEntityFrameworkStores<AppDbContext>()
        .AddDefaultTokenProviders();

    using var provider = services.BuildServiceProvider();

    using var scope = provider.CreateScope();

    var userManager = scope.ServiceProvider
        .GetRequiredService<UserManager<ApplicationUser>>();

    Console.WriteLine($"Usuario objetivo: {usuarioCorreo}");

    var usuario = await userManager.FindByEmailAsync(usuarioCorreo);

    if (usuario is null)
    {
        throw new InvalidOperationException(
            "No existe un usuario con ese correo."
        );
    }

    Console.WriteLine($"ID encontrado: {usuario.Id}");

    if (!usuario.Activo)
    {
        throw new InvalidOperationException(
            "El usuario está desactivado. No se modificó su contraseña."
        );
    }

    Console.WriteLine();
    Console.WriteLine("Escribe la nueva contraseña.");
    Console.WriteLine("La contraseña debe tener mínimo 8 caracteres y un número.");
    Console.WriteLine();

    var password = LeerPassword("Nueva contraseña: ");
    var confirmacion = LeerPassword("Confirma la contraseña: ");

    if (password != confirmacion)
    {
        throw new InvalidOperationException(
            "Las contraseñas no coinciden."
        );
    }

    var token = await userManager.GeneratePasswordResetTokenAsync(usuario);

    var resultado = await userManager.ResetPasswordAsync(
        usuario,
        token,
        password
    );

    if (!resultado.Succeeded)
    {
        Console.WriteLine();
        Console.WriteLine("No se pudo restablecer la contraseña:");

        foreach (var error in resultado.Errors)
        {
            Console.WriteLine($"- {error.Description}");
        }

        return;
    }

    Console.WriteLine();
    Console.WriteLine("======================================");
    Console.WriteLine(" CONTRASEÑA ACTUALIZADA CORRECTAMENTE");
    Console.WriteLine("======================================");
    Console.WriteLine("El usuario puede iniciar sesión.");
    Console.WriteLine("No se modificaron otros usuarios ni membresías.");
}
catch (Exception ex)
{
    Console.WriteLine();
    Console.WriteLine($"ERROR: {ex.Message}");
}

static string LeerPassword(string mensaje)
{
    Console.Write(mensaje);

    var caracteres = new List<char>();

    while (true)
    {
        var tecla = Console.ReadKey(intercept: true);

        if (tecla.Key == ConsoleKey.Enter)
        {
            Console.WriteLine();
            break;
        }

        if (tecla.Key == ConsoleKey.Backspace)
        {
            if (caracteres.Count > 0)
            {
                caracteres.RemoveAt(caracteres.Count - 1);
                Console.Write("\b \b");
            }

            continue;
        }

        if (!char.IsControl(tecla.KeyChar))
        {
            caracteres.Add(tecla.KeyChar);
            Console.Write("*");
        }
    }

    return new string(caracteres.ToArray());
}
