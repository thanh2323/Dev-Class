using System.Net;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.DependencyInjection;

namespace DevClass.UnitTests.Smoke;

public class SolutionSmokeTests
{
    [Fact]
    public async Task BuildApp_StartsAndServesHealthEndpoint()
    {
        await using var app = Program.BuildApp(Array.Empty<string>());
        app.Urls.Add("http://127.0.0.1:0");

        await app.StartAsync();

        var addresses = app.Services
            .GetRequiredService<IServer>()
            .Features
            .Get<IServerAddressesFeature>();

        var address = Assert.Single(addresses!.Addresses);

        using var httpClient = new HttpClient();
        var response = await httpClient.GetAsync($"{address}/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        await app.StopAsync();
    }
}
