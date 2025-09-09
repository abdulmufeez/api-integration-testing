using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;

namespace Weather.Api.Tests.Integration;

// this is to generate certain fake apis which are using in api project
public class Fake3rdPartyApiServer : IDisposable
{
    // Here you can make/generate any real world third party api with this fake server
    public void GenerateAnyFakeApiResponse()
    {
        _server?.Given(Request.Create()
            .WithPath("/test")
            .UsingPost())
            .RespondWith(Response.Create()
                .WithBody("Hello")
                .WithHeader("content-type", "application/json")
                .WithStatusCode(200));
    }

    // Below Settings will be for server conf

    private WireMockServer? _server;
    public string? Url => _server?.Url;
    private bool _disposed = false;

    public void StartServer()
    {
        _server = WireMockServer.Start();
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                // Dispose managed resources
                _server?.Stop();
                _server?.Dispose();
            }
            // Dispose unmanaged resources if any

            System.Console.WriteLine("Dispose called");
            _disposed = true;
        }
    }
}
