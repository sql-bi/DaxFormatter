namespace Dax.Formatter.Transport;

/// <summary>
/// The <see cref="HttpClient"/> used by every client that wasn't given one. It is created on first use and lives
/// as long as the process, so all clients share its connections.
/// </summary>
internal static class SharedHttpClient
{
    private static readonly Lazy<HttpClient> s_instance = new(Create);

    public static HttpClient Instance => s_instance.Value;

    private static HttpClient Create()
    {
#if NET
        var client = CreateWithPooledConnections();
#else
        // On .NET Framework this client opens at most ServicePointManager.DefaultConnectionLimit connections to
        // the service: 2, unless the application changes it. Any further request waits for a free connection
        // while its timeout is already running.
        var client = new HttpClient();
#endif

        // Each attempt has its own timer, and nothing else should end it.
        client.Timeout = Timeout.InfiniteTimeSpan;
        return client;
    }

#if NET
    private static HttpClient CreateWithPooledConnections()
    {
        // A browser has no sockets, so the platform's default handler is the only choice.
        if (!SocketsHttpHandler.IsSupported)
        {
            return new HttpClient();
        }

        SocketsHttpHandler? handler = null;
        try
        {
            handler = new SocketsHttpHandler();

            // Recycle connections periodically so that a DNS change for the service is picked up.
            handler.PooledConnectionLifetime = TimeSpan.FromMinutes(5);
            handler.ConnectTimeout = TimeSpan.FromSeconds(15);

            var client = new HttpClient(handler, disposeHandler: true);
            handler = null;
            return client;
        }
        finally
        {
            handler?.Dispose();
        }
    }
#endif
}
