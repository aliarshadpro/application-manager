using AliArshadPro.ApplicationManager.Common.Extensions;
using AliArshadPro.ApplicationManager.Common.Interfaces.Transaction;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using Cortex.Mediator.Commands;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;

namespace AliArshadPro.ApplicationManager.Common.UnitTests.Extensions;

public class TransactionExtensionsTests
{
    [Fact]
    public void AddTransactionServices_RegistersRollbackContextAndBehavior()
    {
        var services = new ServiceCollection();

        services.AddTransactionServices();

        services.Should().Contain(sd => sd.ServiceType == typeof(IRollbackContext));
        services.Should().Contain(sd => sd.ServiceType.IsGenericType &&
            sd.ServiceType.GetGenericTypeDefinition() == typeof(ICommandPipelineBehavior<,>));
    }

    [Fact]
    public void AddTransactionalCommandHandler_RegistersHandlerInterfaces()
    {
        var services = new ServiceCollection();

        services.AddTransactionalCommandHandler<TestCommand, Response, TestHandler>();

        services.Should().Contain(sd => sd.ServiceType == typeof(ICommandHandler<TestCommand, Response>));
        services.Should().Contain(sd => sd.ServiceType == typeof(ITransactionalCommandHandler<TestCommand, Response>));
    }

    public sealed record TestCommand : ICommand<Response>;

    public sealed class TestHandler : ITransactionalCommandHandler<TestCommand, Response>
    {
        public Task<Response> Handle(TestCommand request, CancellationToken cancellationToken)
        {
            return Task.FromResult(Response.Success());
        }
    }
}
