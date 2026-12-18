using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Reflection;

namespace FactoryCalculator.PixelTests;

// Written by Claude (pixel tests). Starts the page (FactoryCalculator.Web) one time for all pixel tests,
// on a free port, and stops it when the tests are done. The tests ask it for the address (Url).
public sealed class PageServer : IAsyncLifetime
{
    private Process? process;

    // The address of the running page, like "http://localhost:51234".
    public string Url { get; private set; } = "";

    public async ValueTask InitializeAsync()
    {
        Url = $"http://localhost:{FreePort()}";

        // "dotnet run" in the Web folder, like you do by hand. --no-build: the build of this project built the page already.
        // The page must come from the same build as these tests (Debug or Release), or an old page would be tested.
        var configuration = typeof(PageServer).Assembly.GetCustomAttribute<AssemblyConfigurationAttribute>()?.Configuration ?? "Debug";
        var start = new ProcessStartInfo("dotnet", $"run --no-build --no-launch-profile --configuration {configuration}")
        {
            WorkingDirectory = Environment.GetEnvironmentVariable("FACTORY_BENCHMARK_WEB_DIR")
                ?? Path.Combine(V9Folder(), "FactoryCalculator.Web"),
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        start.Environment["ASPNETCORE_URLS"] = Url;
        start.Environment["ASPNETCORE_ENVIRONMENT"] = "Development";

        process = Process.Start(start)!;
        // Read what the page prints and throw it away, so the page never waits for a reader.
        process.OutputDataReceived += (sender, line) => { };
        process.ErrorDataReceived += (sender, line) => { };
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        await WaitUntilThePageAnswers();
    }

    public ValueTask DisposeAsync()
    {
        if (process is not null && !process.HasExited)
        {
            // "dotnet run" starts the page as a second program, so stop both.
            process.Kill(entireProcessTree: true);
        }
        process?.Dispose();
        return ValueTask.CompletedTask;
    }

    // Asks the page for its start file every half second, for 2 minutes at most.
    private async Task WaitUntilThePageAnswers()
    {
        using var http = new HttpClient();
        var stop = DateTime.UtcNow.AddMinutes(2);
        while (DateTime.UtcNow < stop)
        {
            if (process!.HasExited)
            {
                throw new InvalidOperationException("The page stopped right after its start. Try \"dotnet run\" in FactoryCalculator.Web by hand.");
            }
            try
            {
                var answer = await http.GetAsync(Url);
                if (answer.IsSuccessStatusCode)
                {
                    return;
                }
            }
            catch (HttpRequestException)
            {
                // not ready yet
            }
            await Task.Delay(500);
        }
        throw new TimeoutException($"The page did not answer on {Url} within 2 minutes.");
    }

    // A port that no other program uses: Windows picks one when the port is 0.
    private static int FreePort()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port;
    }

    // The V9 folder: go up from the folder of the test program until FactoryCalculator.Web is there.
    private static string V9Folder()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder is not null && !Directory.Exists(Path.Combine(folder.FullName, "FactoryCalculator.Web")))
        {
            folder = folder.Parent;
        }
        return folder?.FullName ?? throw new DirectoryNotFoundException("FactoryCalculator.Web was not found above the test program.");
    }
}

// All pixel tests share one running page.
[CollectionDefinition("Page")]
public class PageCollection : ICollectionFixture<PageServer>;
