using System.Net;
using System.Text.Json.Nodes;
using Bunit;
using FactoryCalculator.Web.Components;
using FactoryCalculator.Web.Pages;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;

namespace FactoryCalculator.Tests.Web;

public class HomeLoadingTests : BunitContext
{
    private readonly RecipeResponses responses = new();
    private readonly ManualTimeProvider clock = new();

    public HomeLoadingTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddSingleton<TimeProvider>(clock);
        Services.AddSingleton(new HttpClient(responses) { BaseAddress = new Uri("http://localhost/") });
    }

    private static void AssertLoadError(IRenderedComponent<Home> page)
    {
        Assert.NotEmpty(page.Find(".recipe-load-error[role='alert']").TextContent.Trim());
        Assert.Equal("Retry", page.Find(".recipe-retry").TextContent.Trim());
        Assert.False(page.Find(".recipe-retry").HasAttribute("disabled"));
        Assert.Empty(page.FindAll(".loading"));
        Assert.Empty(page.FindAll("#item"));
        Assert.Empty(page.FindAll(".output"));
    }

    [Theory]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    [InlineData(HttpStatusCode.NotFound)]
    public void HttpFailure_ShowsAnErrorAndRetry(HttpStatusCode status)
    {
        responses.Reply(status);

        var page = Render<Home>();

        AssertLoadError(page);
        Assert.Contains("Could not load recipes", page.Find(".recipe-load-error").TextContent);
        Assert.Equal(1, responses.Requests);
    }

    [Fact]
    public void NetworkFailure_ShowsAnErrorAndRetry()
    {
        responses.Fail(new HttpRequestException("Network unavailable"));

        var page = Render<Home>();

        AssertLoadError(page);
        Assert.Contains("Could not load recipes", page.Find(".recipe-load-error").TextContent);
    }

    [Fact]
    public void Timeout_ShowsAnErrorAndRetry()
    {
        responses.Fail(new TaskCanceledException("Request timed out"));

        var page = Render<Home>();

        AssertLoadError(page);
        Assert.Contains("timed out", page.Find(".recipe-load-error").TextContent);
    }

    [Theory]
    [InlineData("{")]
    [InlineData("null")]
    [InlineData("{\"recipes\": []}")]
    [InlineData("{\"items\": [], \"recipes\": [{\"id\": \"10000000-0000-0000-0000-000000000001\", \"machine\": \"Miner\", \"inputs\": null, \"outputs\": []}]}")]
    public void InvalidRecipeData_ShowsAnErrorAndRetry(string json)
    {
        responses.Reply(HttpStatusCode.OK, json);

        var page = Render<Home>();

        AssertLoadError(page);
        Assert.Contains("Recipe data", page.Find(".recipe-load-error").TextContent);
    }

    [Fact]
    public void UnknownItemId_TheErrorIncludesTheIdFromTheSpec()
    {
        const string unknownId = "99999999-9999-9999-9999-999999999999";
        var json = JsonNode.Parse(TestRecipes.Json())!;
        json["recipes"]![0]!["outputs"]![0]!["itemId"] = unknownId;
        responses.Reply(HttpStatusCode.OK, json.ToJsonString());

        var page = Render<Home>();

        AssertLoadError(page);
        Assert.Contains(unknownId, page.Find(".recipe-load-error").TextContent);
    }

    [Fact]
    public async Task DuplicateRecipeId_ShowsTheIdAndCanRetryACorrectedFile()
    {
        var json = JsonNode.Parse(TestRecipes.Json())!;
        var duplicateId = json["recipes"]![0]!["id"]!.GetValue<string>();
        json["recipes"]![1]!["id"] = duplicateId;
        responses.Reply(HttpStatusCode.OK, json.ToJsonString());
        responses.Reply(HttpStatusCode.OK, TestRecipes.Json());

        var page = Render<Home>();

        AssertLoadError(page);
        Assert.Contains("Duplicate recipe id", page.Find(".recipe-load-error").TextContent);
        Assert.Contains(duplicateId, page.Find(".recipe-load-error").TextContent);

        await page.Find(".recipe-retry").ClickAsync(new MouseEventArgs());

        page.WaitForElement("#item");
        Assert.Empty(page.FindAll(".recipe-load-error"));
        Assert.Equal(2, responses.Requests);
    }

    [Fact]
    public async Task Retry_ShowsLoadingThenAWorkingCalculator()
    {
        responses.Reply(HttpStatusCode.ServiceUnavailable);
        var pending = responses.Hold();
        var page = Render<Home>();
        AssertLoadError(page);

        var retry = page.Find(".recipe-retry").ClickAsync(new MouseEventArgs());
        await page.InvokeAsync(() => { });

        Assert.Equal(2, responses.Requests);
        Assert.Equal("Loading recipes...", page.Find(".loading").TextContent.Trim());
        Assert.Empty(page.FindAll(".recipe-load-error"));
        Assert.Empty(page.FindAll(".recipe-retry"));
        Assert.Empty(page.FindAll("#item"));
        pending.SetResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(TestRecipes.Json()) });
        await retry.WaitAsync(TimeSpan.FromSeconds(2), Xunit.TestContext.Current.CancellationToken);

        page.WaitForElement("#item").Change(TestItems.IronOre.Id.ToString());
        var input = page.Find("#rate").InputAsync(new ChangeEventArgs { Value = "60" });
        await page.InvokeAsync(() => clock.Advance(TimeSpan.FromMilliseconds(200)));
        await input.WaitAsync(TimeSpan.FromSeconds(2), Xunit.TestContext.Current.CancellationToken);
        Assert.Equal(60, page.FindComponent<ManifoldView>().Instance.Plan.Wanted);
        Assert.Empty(page.FindAll(".loading"));
        Assert.Empty(page.FindAll(".recipe-load-error"));
        Assert.Empty(page.FindAll(".recipe-retry"));
    }

    [Fact]
    public async Task Retry_AnotherFailureStillAllowsRetry()
    {
        responses.Reply(HttpStatusCode.ServiceUnavailable);
        responses.Reply(HttpStatusCode.ServiceUnavailable);
        var page = Render<Home>();

        await page.Find(".recipe-retry").ClickAsync(new MouseEventArgs());

        AssertLoadError(page);
        Assert.Equal(2, responses.Requests);
    }

    [Fact]
    public async Task Retry_AfterInvalidDataCanLoadACorrectedFile()
    {
        responses.Reply(HttpStatusCode.OK, "{");
        responses.Reply(HttpStatusCode.OK, TestRecipes.Json());
        var page = Render<Home>();

        await page.Find(".recipe-retry").ClickAsync(new MouseEventArgs());

        Assert.Single(page.FindAll("#item"));
        Assert.Empty(page.FindAll(".recipe-load-error"));
        Assert.Equal(2, responses.Requests);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ClosingThePage_CancelsInitialOrRetriedDownload(bool retrying)
    {
        if (retrying) responses.Reply(HttpStatusCode.ServiceUnavailable);
        responses.Hold();
        var page = Render<Home>();
        Task? retry = null;
        if (retrying) retry = page.Find(".recipe-retry").ClickAsync(new MouseEventArgs());
        await page.InvokeAsync(() => { });
        Assert.Single(page.FindAll(".loading"));

        await DisposeComponentsAsync();

        Assert.True(responses.LastToken.IsCancellationRequested);
        if (retry is not null)
            await retry.WaitAsync(TimeSpan.FromSeconds(2), Xunit.TestContext.Current.CancellationToken);
    }

    private sealed class RecipeResponses : HttpMessageHandler
    {
        private readonly Queue<Func<CancellationToken, Task<HttpResponseMessage>>> replies = new();
        public int Requests { get; private set; }
        public CancellationToken LastToken { get; private set; }

        public void Reply(HttpStatusCode status, string text = "") => replies.Enqueue(_ =>
            Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(text) }));

        public void Fail(Exception error) => replies.Enqueue(_ => Task.FromException<HttpResponseMessage>(error));

        public TaskCompletionSource<HttpResponseMessage> Hold()
        {
            var pending = new TaskCompletionSource<HttpResponseMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
            replies.Enqueue(token => pending.Task.WaitAsync(token));
            return pending;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Assert.Equal("/recipes.json", request.RequestUri!.AbsolutePath);
            Assert.NotEmpty(replies);
            Requests++;
            LastToken = cancellationToken;
            return replies.Dequeue()(cancellationToken);
        }
    }
}
