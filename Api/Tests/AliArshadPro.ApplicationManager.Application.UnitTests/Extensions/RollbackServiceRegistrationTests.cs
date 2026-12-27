using AliArshadPro.ApplicationManager.Application.Extensions;
using AliArshadPro.ApplicationManager.Application.Roles.Commands;
using AliArshadPro.ApplicationManager.Application.Roles.Dto;
using AliArshadPro.ApplicationManager.Common.Interfaces.Transaction;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Extensions;

public class RollbackServiceRegistrationTests
{
    [Fact]
    public void AddRollbackCommandHandlers_RegistersTransactionalHandlers()
    {
        var services = new ServiceCollection();

        services.AddRollbackCommandHandlers();

        services.Should().Contain(sd =>
            sd.ServiceType == typeof(ITransactionalCommandHandler<CreateRoleCommandWithRollback, Response>));
        services.Should().Contain(sd =>
            sd.ServiceType == typeof(ITransactionalCommandHandler<UpdateRoleCommandWithRollback, Response<RoleDto>>));
        services.Should().Contain(sd =>
            sd.ServiceType == typeof(ITransactionalCommandHandler<DeleteRoleCommandWithRollback, Response>));
    }

    [Fact]
    public void AddTransactionPipeline_RegistersTransactionServices()
    {
        var services = new ServiceCollection();

        services.AddTransactionPipeline();

        services.Should().Contain(sd => sd.ServiceType == typeof(IRollbackContext));
        services.Should().Contain(sd => sd.ServiceType == typeof(Cortex.Mediator.Commands.ICommandPipelineBehavior<,>));
    }
}
