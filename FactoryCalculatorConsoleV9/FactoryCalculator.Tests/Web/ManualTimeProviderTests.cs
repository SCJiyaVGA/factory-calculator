namespace FactoryCalculator.Tests.Web;

public class ManualTimeProviderTests
{
    [Fact]
    public async Task Delay_CompletesAtTheRequestedTime_AndCancellationRemovesItsTimer()
    {
        var clock = new ManualTimeProvider();
        var delay = Task.Delay(TimeSpan.FromMilliseconds(200), clock, TestContext.Current.CancellationToken);

        clock.Advance(TimeSpan.FromMilliseconds(199));
        Assert.False(delay.IsCompleted);
        clock.Advance(TimeSpan.FromMilliseconds(1));
        await delay.WaitAsync(TimeSpan.FromSeconds(2), TestContext.Current.CancellationToken);
        Assert.Equal(0, clock.ActiveTimers);

        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        var cancelledDelay = Task.Delay(TimeSpan.FromMilliseconds(200), clock, cancellation.Token);
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => cancelledDelay);
        Assert.Equal(0, clock.ActiveTimers);
        clock.Advance(TimeSpan.FromSeconds(1));
        Assert.True(cancelledDelay.IsCanceled);
    }
}
