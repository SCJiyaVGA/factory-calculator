// Written by Claude for the page tests (week 6, #26: the page downloads recipes.json).
// Why this file: a test has no web server. The page gets an HttpClient (with @inject),
// and every HttpClient sends its requests through a "handler". This handler is a fake server:
// it answers from the test, not from the internet. No new package is needed.
//
// The "door": the answer waits until the test calls OpenDoor().
// - Opened at the start: the page gets the recipes at once (most tests).
// - Closed: the page must wait, so a test can see "Loading recipes" first.
using System.Net;

namespace FactoryCalculator.Tests.Web;

public class FakeRecipeServer : HttpMessageHandler
{
    private readonly string _json;
    private readonly TaskCompletionSource _door = new();

    // Every path the page asked for, like "/recipes.json".
    public List<string> AskedPaths { get; } = [];

    public FakeRecipeServer(string json, bool doorOpen)
    {
        _json = json;
        if (doorOpen)
        {
            OpenDoor();
        }
    }

    // Lets the waiting answer go out. Like the download that finishes.
    public void OpenDoor() => _door.TrySetResult();

    // A ready HttpClient for the page. The address is only a name: nothing goes to the internet.
    public HttpClient Client() => new(this) { BaseAddress = new Uri("http://localhost/") };

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        AskedPaths.Add(request.RequestUri!.AbsolutePath);

        // Wait behind the door, like a slow download.
        await _door.Task.WaitAsync(cancellationToken);

        // Only recipes.json exists on this server. Anything else is "404 Not Found".
        if (request.RequestUri.AbsolutePath != "/recipes.json")
        {
            return new HttpResponseMessage(HttpStatusCode.NotFound);
        }
        return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(_json) };
    }
}
