using AliArshadPro.ApplicationManager.Common.Interfaces.Transaction;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Common.Services.Transaction;
using Cortex.Mediator.Commands;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace AliArshadPro.ApplicationManager.Common.UnitTests.Services.Transaction;

public class BaseTransactionalCommandHandlerTests
{
    [Fact]
    public async Task Handle_Success_DoesNotExecuteRollback()
    {
        using var context = CreateContext(out var connection);
        using (connection)
        {
            var handler = new TestHandler(context);
            handler.RegisterRollbackAction = true;

            var response = await handler.Handle(new TestCommand(), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            handler.RollbackExecuted.Should().BeFalse();
        }
    }

    [Fact]
    public async Task Handle_Failure_ExecutesRollback()
    {
        using var context = CreateContext(out var connection);
        using (connection)
        {
            var handler = new TestHandler(context)
            {
                RegisterRollbackAction = true,
                ReturnFailure = true
            };

            var response = await handler.Handle(new TestCommand(), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
            handler.RollbackExecuted.Should().BeTrue();
        }
    }

    [Fact]
    public async Task Handle_Exception_ExecutesRollbackAndThrows()
    {
        using var context = CreateContext(out var connection);
        using (connection)
        {
            var handler = new TestHandler(context)
            {
                RegisterRollbackAction = true,
                ThrowException = true
            };

            var act = async () => await handler.Handle(new TestCommand(), TestContext.Current.CancellationToken);

            await act.Should().ThrowAsync<InvalidOperationException>();
            handler.RollbackExecuted.Should().BeTrue();
        }
    }

    [Fact]
    public async Task RegisterEntityCreationRollback_RemovesEntity()
    {
        using var context = CreateContext(out var connection);
        using (connection)
        {
            var entity = new SampleEntity { Id = Guid.NewGuid(), Name = "created" };
            context.Entities.Add(entity);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new TestHandler(context);
            using var rollbackContext = new RollbackContext(NullLogger<RollbackContext>.Instance);

            handler.ExposeRegisterEntityCreationRollback(rollbackContext, entity.Id, "remove");
            await rollbackContext.ExecuteRollbackAsync(TestContext.Current.CancellationToken);

            var reloaded = await context.Entities.FindAsync([entity.Id], TestContext.Current.CancellationToken);
            reloaded.Should().BeNull();
        }
    }

    [Fact]
    public async Task RegisterEntityDeletionRollback_RestoresEntity()
    {
        using var context = CreateContext(out var connection);
        using (connection)
        {
            var entity = new SampleEntity { Id = Guid.NewGuid(), Name = "deleted" };
            context.Entities.Add(entity);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            context.Entities.Remove(entity);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new TestHandler(context);
            using var rollbackContext = new RollbackContext(NullLogger<RollbackContext>.Instance);

            handler.ExposeRegisterEntityDeletionRollback(rollbackContext, entity, "restore");
            await rollbackContext.ExecuteRollbackAsync(TestContext.Current.CancellationToken);

            var restored = await context.Entities.FindAsync([entity.Id], TestContext.Current.CancellationToken);
            restored.Should().NotBeNull();
            restored!.Name.Should().Be("deleted");
        }
    }

    [Fact]
    public async Task RegisterEntityUpdateRollback_RestoresOriginalValues()
    {
        using var context = CreateContext(out var connection);
        using (connection)
        {
            var entity = new SampleEntity { Id = Guid.NewGuid(), Name = "original" };
            context.Entities.Add(entity);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var original = new SampleEntity { Id = entity.Id, Name = entity.Name };

            entity.Name = "updated";
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new TestHandler(context);
            using var rollbackContext = new RollbackContext(NullLogger<RollbackContext>.Instance);

            handler.ExposeRegisterEntityUpdateRollback(rollbackContext, original, entity.Id, "revert");
            await rollbackContext.ExecuteRollbackAsync(TestContext.Current.CancellationToken);

            var reverted = await context.Entities.FindAsync([entity.Id], TestContext.Current.CancellationToken);
            reverted.Should().NotBeNull();
            reverted!.Name.Should().Be("original");
        }
    }

    [Fact]
    public void IsFailureResponse_DetectsFailureVariants()
    {
        using var context = CreateContext(out var connection);
        using (connection)
        {
            var handler = new TestHandler(context);

            handler.ExposeIsFailureResponse(Response.Success()).Should().BeFalse();
            handler.ExposeIsFailureResponse(Response.Fail("bad")).Should().BeTrue();
        }
    }

    [Fact]
    public void IsFailureResponseObject_DetectsFailureVariants()
    {
        using var context = CreateContext(out var connection);
        using (connection)
        {
            var handler = new TestObjectHandler(context);

            handler.ExposeIsFailureResponse(Response<object>.Success(new object())).Should().BeFalse();
            handler.ExposeIsFailureResponse(Response<object>.Fail("bad")).Should().BeTrue();
            handler.ExposeIsFailureResponse(null!).Should().BeTrue();
        }
    }

    private static TestDbContext CreateContext(out SqliteConnection connection)
    {
        connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseSqlite(connection)
            .Options;
        var context = new TestDbContext(options);
        context.Database.EnsureCreated();
        return context;
    }

    private sealed class TestDbContext(DbContextOptions<TestDbContext> options) : DbContext(options)
    {
        public DbSet<SampleEntity> Entities => Set<SampleEntity>();
    }

    private sealed class SampleEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public sealed record TestCommand : ICommand<Response>;
    public sealed record TestObjectCommand : ICommand<Response<object>>;

    private sealed class TestHandler(TestDbContext context)
        : BaseTransactionalCommandHandler<TestCommand, Response>(
            context,
            NullLogger<TestHandler>.Instance,
            NullLoggerFactory.Instance)
    {
        public bool ReturnFailure { get; set; }
        public bool ThrowException { get; set; }
        public bool RegisterRollbackAction { get; set; }
        public bool RollbackExecuted { get; private set; }

        protected override Task<Response> ExecuteCommandAsync(
            TestCommand request,
            IRollbackContext rollbackContext,
            CancellationToken cancellationToken)
        {
            if (RegisterRollbackAction)
            {
                rollbackContext.RegisterRollbackAction(
                    _ =>
                    {
                        RollbackExecuted = true;
                        return Task.CompletedTask;
                    },
                    "test rollback",
                    priority: 1);
            }

            if (ThrowException)
            {
                throw new InvalidOperationException("boom");
            }

            return Task.FromResult(ReturnFailure ? Response.Fail("bad") : Response.Success());
        }

        public void ExposeRegisterEntityDeletionRollback(IRollbackContext rollbackContext, SampleEntity entity, string description)
            => RegisterEntityDeletionRollback(rollbackContext, entity, description);

        public void ExposeRegisterEntityCreationRollback(IRollbackContext rollbackContext, object entityId, string description)
            => RegisterEntityCreationRollback<SampleEntity>(rollbackContext, entityId, description);

        public void ExposeRegisterEntityUpdateRollback(IRollbackContext rollbackContext, SampleEntity originalEntity, object entityId, string description)
            => RegisterEntityUpdateRollback(rollbackContext, originalEntity, entityId, description);

        public bool ExposeIsFailureResponse(Response response) => IsFailureResponse(response);
    }

    private sealed class TestObjectHandler(TestDbContext context)
        : BaseTransactionalCommandHandler<TestObjectCommand, Response<object>>(
            context,
            NullLogger<TestObjectHandler>.Instance,
            NullLoggerFactory.Instance)
    {
        protected override Task<Response<object>> ExecuteCommandAsync(
            TestObjectCommand request,
            IRollbackContext rollbackContext,
            CancellationToken cancellationToken)
        {
            return Task.FromResult(Response<object>.Success(new object()));
        }

        public bool ExposeIsFailureResponse(Response<object> response) => IsFailureResponse(response);
    }
}
