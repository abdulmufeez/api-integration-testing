using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Testcontainers.Redis;

namespace Weather.Api.Tests.Integration;

// Use this class in test file class as
// [Collection("Api Collection Factory")]
// public class classname
// By doing this, we dont need to start the api project per test file in test project

// Link fixture to collection name
// This class has no code, it’s just a glue between name and fixture
[CollectionDefinition("Api Collection Factory")]
public class WeatherApiCollectionBrigde : ICollectionFixture<WeatherApiCollectionFactory> { }
public class WeatherApiCollectionFactory :
    WebApplicationFactory<IApiMarker>,
    IAsyncLifetime
{
    // With this, you can create, start and distory docker containers just for needed to tests
    // because they several database support in them, we can simplify the above configuration
    // so we first need to check the support from website make it simpler here
    private readonly RedisContainer _redisContainer =
        new RedisBuilder()
            .WithImage("redis:latest")
            .WithName("redis")
            .WithPortBinding(6379, 6379)
            .WithCommand("redis-server", "--appendonly", "yes", "--replicaof", "no one")
            .Build();

    // This is fake api server used instead of original third party apis
    private readonly Fake3rdPartyApiServer _Fake3rdPartyApiServer = new Fake3rdPartyApiServer();

    // With this approach you can alter the main project settings
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Clearing the logging meant to run on prod or development
        // builder.ConfigureLogging(logging =>
        // {
        //     logging.ClearProviders();
        // });

        // i can also change the proj env
        // builder.UseEnvironment("developement");


        // Altering orginal services from the main project 
        // builder.ConfigureTestServices(services =>
        // {
        //     // here removing any services which is meant to run on prod
        //     // services.RemoveAll(typeof(IApiMarker));

        //     // here adding any services which is meant to run on test
        //     // services.AddSingleton<IApiMarker>();
        // });

        // here you can alter the service which calls the third party apis
        // var url = _Fake3rdPartyApiServer.Url;
    }

    public async Task InitializeAsync()
    {
        _Fake3rdPartyApiServer.StartServer();
        _Fake3rdPartyApiServer.GenerateAnyFakeApiResponse();
        await _redisContainer.StartAsync();
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        _Fake3rdPartyApiServer.Dispose();
        await _redisContainer.DisposeAsync();
    }
}

