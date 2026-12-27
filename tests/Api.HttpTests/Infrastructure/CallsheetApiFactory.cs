using api.Contexts;
using api.Repositories;
using api.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using NSubstitute;

namespace Api.HttpTests.Infrastructure;

internal sealed class CallsheetApiFactory : WebApplicationFactory<Program>
{
    public ICallsheetService Service { get; } = Substitute.For<ICallsheetService>();

    protected override IHost CreateHost(IHostBuilder builder)
    {
        // Program reads this setting before it builds the host or applies test services.
        builder.UseEnvironment("Testing");
        builder.ConfigureHostConfiguration(config => config.AddInMemoryCollection(
            new Dictionary<string, string?> { ["ConnectionStrings:Application"] = "unused-in-http-tests" }));

        return base.CreateHost(builder);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<CallsheetContext>();
            services.RemoveAll<ICallsheetRepository>();
            services.RemoveAll<ICallsheetService>();
            services.AddSingleton(Service);
        });
    }
}
