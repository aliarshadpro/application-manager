using System.Transactions;
using AliArshadPro.ApplicationManager.Common.Interfaces.Transaction;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Common.Services.Transaction;
using Cortex.Mediator.Commands;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace AliArshadPro.ApplicationManager.Common.UnitTests.Services.Transaction;

public class TransactionalCommandBehaviorTests
{
    [Fact]
    public async Task Handle_WhenNoTransactionalHandler_ReturnsNextResult()
    {
        var services = new ServiceCollection().BuildServiceProvider();
        var transactionService = new Mock<ITransactionService>();
        var behavior = new TransactionalCommandBehavior<TestCommand, Response>(
            transactionService.Object,
            services,
            NullLogger<TransactionalCommandBehavior<TestCommand, Response>>.Instance,
            NullLoggerFactory.Instance);

        var response = await behavior.Handle(new TestCommand(), () => Task.FromResult(Response.Success()), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();
        transactionService.Verify(x => x.CreateAsyncTransactionScope(It.IsAny<IsolationLevel>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenTransactionalHandler_ReturnsSuccessAndCreatesScope()
    {
        var services = new ServiceCollection();
        services.AddSingleton<ITransactionalCommandHandler<TestCommand, Response>, TestHandler>();
        var provider = services.BuildServiceProvider();

        var transactionService = new Mock<ITransactionService>();
        transactionService.Setup(x => x.CreateAsyncTransactionScope(It.IsAny<IsolationLevel>()))
            .Returns(new TransactionScope(TransactionScopeAsyncFlowOption.Enabled));

        var behavior = new TransactionalCommandBehavior<TestCommand, Response>(
            transactionService.Object,
            provider,
            NullLogger<TransactionalCommandBehavior<TestCommand, Response>>.Instance,
            NullLoggerFactory.Instance);

        var response = await behavior.Handle(new TestCommand(), () => Task.FromResult(Response.Success()), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();
        transactionService.Verify(x => x.CreateAsyncTransactionScope(It.IsAny<IsolationLevel>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenFailureResponse_ReturnsFailure()
    {
        var services = new ServiceCollection();
        services.AddSingleton<ITransactionalCommandHandler<TestCommand, Response>, TestHandler>();
        var provider = services.BuildServiceProvider();

        var transactionService = new Mock<ITransactionService>();
        transactionService.Setup(x => x.CreateAsyncTransactionScope(It.IsAny<IsolationLevel>()))
            .Returns(new TransactionScope(TransactionScopeAsyncFlowOption.Enabled));

        var behavior = new TransactionalCommandBehavior<TestCommand, Response>(
            transactionService.Object,
            provider,
            NullLogger<TransactionalCommandBehavior<TestCommand, Response>>.Instance,
            NullLoggerFactory.Instance);

        var response = await behavior.Handle(new TestCommand(), () => Task.FromResult(Response.Fail("bad")), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeFalse();
        transactionService.Verify(x => x.CreateAsyncTransactionScope(It.IsAny<IsolationLevel>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenNextThrows_PropagatesException()
    {
        var services = new ServiceCollection();
        services.AddSingleton<ITransactionalCommandHandler<TestCommand, Response>, TestHandler>();
        var provider = services.BuildServiceProvider();

        var transactionService = new Mock<ITransactionService>();
        transactionService.Setup(x => x.CreateAsyncTransactionScope(It.IsAny<IsolationLevel>()))
            .Returns(new TransactionScope(TransactionScopeAsyncFlowOption.Enabled));

        var behavior = new TransactionalCommandBehavior<TestCommand, Response>(
            transactionService.Object,
            provider,
            NullLogger<TransactionalCommandBehavior<TestCommand, Response>>.Instance,
            NullLoggerFactory.Instance);

        var act = async () => await behavior.Handle(new TestCommand(), () => throw new InvalidOperationException("boom"), TestContext.Current.CancellationToken);

        await act.Should().ThrowAsync<InvalidOperationException>();
        transactionService.Verify(x => x.CreateAsyncTransactionScope(It.IsAny<IsolationLevel>()), Times.Once);
    }

    public sealed record TestCommand : ICommand<Response>;

    public sealed class TestHandler : ITransactionalCommandHandler<TestCommand, Response>
    {
        public Task<Response> Handle(TestCommand request, CancellationToken cancellationToken)
        {
            return Task.FromResult(Response.Success());
        }
    }

    [Fact]
    public async Task Handle_ResponseObject_UsesTransactionScope()
    {
        var services = new ServiceCollection();
        services.AddSingleton<ITransactionalCommandHandler<TestObjectCommand, Response<object>>, TestObjectHandler>();
        var provider = services.BuildServiceProvider();

        var transactionService = new Mock<ITransactionService>();
        transactionService.Setup(x => x.CreateAsyncTransactionScope(It.IsAny<IsolationLevel>()))
            .Returns(new TransactionScope(TransactionScopeAsyncFlowOption.Enabled));

        var behavior = new TransactionalCommandBehavior<TestObjectCommand, Response<object>>(
            transactionService.Object,
            provider,
            NullLogger<TransactionalCommandBehavior<TestObjectCommand, Response<object>>>.Instance,
            NullLoggerFactory.Instance);

        var response = await behavior.Handle(new TestObjectCommand(), () => Task.FromResult(Response<object>.Success(new object())), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();
        transactionService.Verify(x => x.CreateAsyncTransactionScope(It.IsAny<IsolationLevel>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ResponseObjectFailure_ReturnsFailure()
    {
        var services = new ServiceCollection();
        services.AddSingleton<ITransactionalCommandHandler<TestObjectCommand, Response<object>>, TestObjectHandler>();
        var provider = services.BuildServiceProvider();

        var transactionService = new Mock<ITransactionService>();
        transactionService.Setup(x => x.CreateAsyncTransactionScope(It.IsAny<IsolationLevel>()))
            .Returns(new TransactionScope(TransactionScopeAsyncFlowOption.Enabled));

        var behavior = new TransactionalCommandBehavior<TestObjectCommand, Response<object>>(
            transactionService.Object,
            provider,
            NullLogger<TransactionalCommandBehavior<TestObjectCommand, Response<object>>>.Instance,
            NullLoggerFactory.Instance);

        var response = await behavior.Handle(new TestObjectCommand(), () => Task.FromResult(Response<object>.Fail("bad")), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeFalse();
        transactionService.Verify(x => x.CreateAsyncTransactionScope(It.IsAny<IsolationLevel>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenNextReturnsNull_TreatsAsFailure()
    {
        var services = new ServiceCollection();
        services.AddSingleton<ITransactionalCommandHandler<TestObjectCommand, Response<object>>, TestObjectHandler>();
        var provider = services.BuildServiceProvider();

        var transactionService = new Mock<ITransactionService>();
        transactionService.Setup(x => x.CreateAsyncTransactionScope(It.IsAny<IsolationLevel>()))
            .Returns(new TransactionScope(TransactionScopeAsyncFlowOption.Enabled));

        var behavior = new TransactionalCommandBehavior<TestObjectCommand, Response<object>>(
            transactionService.Object,
            provider,
            NullLogger<TransactionalCommandBehavior<TestObjectCommand, Response<object>>>.Instance,
            NullLoggerFactory.Instance);

        var response = await behavior.Handle(new TestObjectCommand(), () => Task.FromResult<Response<object>?>(null)!, TestContext.Current.CancellationToken);

        response.Should().BeNull();
        transactionService.Verify(x => x.CreateAsyncTransactionScope(It.IsAny<IsolationLevel>()), Times.Once);
    }

    public sealed record TestObjectCommand : ICommand<Response<object>>;

    public sealed class TestObjectHandler : ITransactionalCommandHandler<TestObjectCommand, Response<object>>
    {
        public Task<Response<object>> Handle(TestObjectCommand request, CancellationToken cancellationToken)
        {
            return Task.FromResult(Response<object>.Success(new object()));
        }
    }
}
