using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ServiTec.Infrastructure.Data;
using Testcontainers.MsSql;

namespace ServiTec.IntegrationTests;

public class ServiTecApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    // 1. Contenedor real de SQL Server 2022 en Docker
    private readonly MsSqlContainer _msSqlContainer = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest")
        .WithPassword("ServiTec_Test123!")
        .Build();

    // 2. Interceptamos el arranque de la API para sustituir Azure SQL por el contenedor
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<ServiTecDbContext>));

            if (descriptor != null)
                services.Remove(descriptor);

            services.AddDbContext<ServiTecDbContext>(options =>
                options.UseSqlServer(_msSqlContainer.GetConnectionString()));
        });
    }

    // 3. Se ejecuta una vez antes de los tests: levanta Docker y crea las tablas
    public async Task InitializeAsync()
    {
        await _msSqlContainer.StartAsync();

        using var scope = Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ServiTecDbContext>();
        await dbContext.Database.EnsureCreatedAsync();
    }

    // 4. Se ejecuta una vez al terminar todos los tests: destruye el contenedor
    public new async Task DisposeAsync()
    {
        await _msSqlContainer.DisposeAsync();
    }
}
