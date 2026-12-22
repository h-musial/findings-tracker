using FindingsTracker.Api.Data;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace FindingsTracker.Api.Tests.Integration;

public class ApiFactory : WebApplicationFactory<Program>
{
    public ApiFactory()
    {
        var config = new ConfigurationBuilder()
            .AddUserSecrets<ApiFactory>(optional: true)
            .AddEnvironmentVariables()
            .Build();

        var testConnectionString = config.GetConnectionString("Test")
            ?? throw new InvalidOperationException(
                "ConnectionStrings:Test is missing. Set it with dotnet user-secrets in the test project.");

        if (!testConnectionString.Contains("_test", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Refusing to run: the test database name must contain '_test'.");
        }

        Environment.SetEnvironmentVariable("ConnectionStrings__Default", testConnectionString);
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);

        using var scope = host.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();

        return host;
    }
}
