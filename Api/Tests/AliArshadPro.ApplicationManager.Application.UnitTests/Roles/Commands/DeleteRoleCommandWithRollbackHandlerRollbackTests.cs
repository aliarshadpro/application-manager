using AliArshadPro.ApplicationManager.Application.Roles.Commands;
using AliArshadPro.ApplicationManager.Common.Enums;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Persistence;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Roles.Commands;

public class DeleteRoleCommandWithRollbackHandlerRollbackTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly SqliteConnection _connection;

    public DeleteRoleCommandWithRollbackHandlerRollbackTests()
    {
        _context = TestDbContextFactory.Create(out _connection);
    }

    [Fact]
    public async Task Handle_WhenDeleteFails_ExecutesRollbackAction()
    {
        var role = new ApplicationRole
        {
            Id = Guid.NewGuid(),
            Name = "Role",
            TenantId = Guid.NewGuid(),
            Permissions = new List<Permission>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Read",
                    Value = "read",
                    ApiEndpoint = "/read",
                    HttpVerb = HttpVerbs.Get,
                    ServiceId = Guid.NewGuid()
                }
            }
        };

        var roleManagerMock = new Mock<RoleManager<ApplicationRole>>(
            Mock.Of<IRoleStore<ApplicationRole>>(),
            Array.Empty<IRoleValidator<ApplicationRole>>(),
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            Mock.Of<Microsoft.Extensions.Logging.ILogger<RoleManager<ApplicationRole>>>());

        roleManagerMock.Setup(x => x.FindByIdAsync(role.Id.ToString())).ReturnsAsync(role);
        roleManagerMock.Setup(x => x.DeleteAsync(role))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "delete failed" }));
        roleManagerMock.Setup(x => x.CreateAsync(It.IsAny<ApplicationRole>()))
            .ReturnsAsync(IdentityResult.Success);
        roleManagerMock.Setup(x => x.UpdateAsync(It.IsAny<ApplicationRole>()))
            .ReturnsAsync(IdentityResult.Success);

        var handler = new DeleteRoleCommandWithRollbackHandler(
            roleManagerMock.Object,
            _context,
            NullLogger<DeleteRoleCommandWithRollbackHandler>.Instance,
            NullLoggerFactory.Instance);

        var response = await handler.Handle(new DeleteRoleCommandWithRollback(role.Id), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeFalse();
        roleManagerMock.Verify(x => x.CreateAsync(It.IsAny<ApplicationRole>()), Times.Once);
        roleManagerMock.Verify(x => x.UpdateAsync(It.IsAny<ApplicationRole>()), Times.Once);
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }
}
