using AliArshadPro.ApplicationManager.Common.Interfaces.Transaction;
using AliArshadPro.ApplicationManager.Common.Services.Transaction;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;

namespace AliArshadPro.ApplicationManager.Common.UnitTests.Services.Transaction;

public class RollbackContextTests
{
    [Fact]
    public void RegisterRollbackOperation_Null_Throws()
    {
        var context = new RollbackContext(NullLogger<RollbackContext>.Instance);

        var act = () => context.RegisterRollbackOperation(null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void RegisterRollbackAction_Null_Throws()
    {
        var context = new RollbackContext(NullLogger<RollbackContext>.Instance);

        var act = () => context.RegisterRollbackAction(null!, "test");

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public async Task ExecuteRollbackAsync_OrdersByPriorityDescending()
    {
        var context = new RollbackContext(NullLogger<RollbackContext>.Instance);
        var execution = new List<string>();

        context.RegisterRollbackOperation(new TestRollbackOperation("low", 1, () => execution.Add("low")));
        context.RegisterRollbackOperation(new TestRollbackOperation("high", 10, () => execution.Add("high")));
        context.RegisterRollbackOperation(new TestRollbackOperation("mid", 5, () => execution.Add("mid")));

        await context.ExecuteRollbackAsync(TestContext.Current.CancellationToken);

        execution.Should().Equal("high", "mid", "low");
    }

    [Fact]
    public async Task ExecuteRollbackAsync_WhenOperationThrows_AggregatesExceptions()
    {
        var context = new RollbackContext(NullLogger<RollbackContext>.Instance);

        context.RegisterRollbackOperation(new TestRollbackOperation("ok", 1, () => { }));
        context.RegisterRollbackOperation(new TestRollbackOperation("boom", 2, () => throw new InvalidOperationException("boom")));

        var act = async () => await context.ExecuteRollbackAsync(TestContext.Current.CancellationToken);

        var exception = await act.Should().ThrowAsync<AggregateException>();
        exception.Which.InnerExceptions.Should().ContainSingle(e => e is InvalidOperationException);
    }

    private sealed class TestRollbackOperation(string description, int priority, Action onExecute) : IRollbackOperation
    {
        public string Description { get; } = description;
        public int Priority { get; } = priority;

        public Task ExecuteRollbackAsync(CancellationToken cancellationToken = default)
        {
            onExecute();
            return Task.CompletedTask;
        }
    }
}
