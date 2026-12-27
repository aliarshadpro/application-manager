using AliArshadPro.ApplicationManager.Common.Services.Transaction;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace AliArshadPro.ApplicationManager.Common.UnitTests.Services.Transaction;

public class RollbackOperationsTests
{
    [Fact]
    public async Task CreateEntityCreationRollback_RemovesEntity()
    {
        await using var context = CreateContext();
        var entity = new TestEntity { Id = Guid.NewGuid(), Name = "test" };
        context.TestEntities.Add(entity);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var rollback = RollbackOperations.CreateEntityCreationRollback<TestEntity>(context, entity.Id, "TestEntity");
        rollback.Description.Should().Contain("Delete created TestEntity");
        rollback.Priority.Should().Be(5);

        await rollback.ExecuteRollbackAsync(TestContext.Current.CancellationToken);

        var deleted = await context.TestEntities.FindAsync([entity.Id], TestContext.Current.CancellationToken);
        deleted.Should().BeNull();
    }

    [Fact]
    public async Task CreateEntityCreationRollback_WhenEntityMissing_NoOp()
    {
        await using var context = CreateContext();
        var missingId = Guid.NewGuid();
        var rollback = RollbackOperations.CreateEntityCreationRollback<TestEntity>(context, missingId, "TestEntity");

        await rollback.ExecuteRollbackAsync(TestContext.Current.CancellationToken);

        var deleted = await context.TestEntities.FindAsync([missingId], TestContext.Current.CancellationToken);
        deleted.Should().BeNull();
    }

    [Fact]
    public async Task CreateEntityDeletionRollback_RestoresEntity()
    {
        await using var context = CreateContext();
        var entity = new TestEntity { Id = Guid.NewGuid(), Name = "test" };
        context.TestEntities.Add(entity);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        context.TestEntities.Remove(entity);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var rollback = RollbackOperations.CreateEntityDeletionRollback(context, entity, "TestEntity");
        rollback.Description.Should().Contain("Restore deleted TestEntity");
        rollback.Priority.Should().Be(10);

        await rollback.ExecuteRollbackAsync(TestContext.Current.CancellationToken);

        var restored = await context.TestEntities.FindAsync([entity.Id], TestContext.Current.CancellationToken);
        restored.Should().NotBeNull();
        restored!.Name.Should().Be("test");
    }

    [Fact]
    public async Task CreateEntityUpdateRollback_RestoresOriginalValues()
    {
        await using var context = CreateContext();
        var entity = new TestEntity { Id = Guid.NewGuid(), Name = "original" };
        context.TestEntities.Add(entity);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var originalSnapshot = new TestEntity { Id = entity.Id, Name = entity.Name };

        entity.Name = "updated";
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var rollback = RollbackOperations.CreateEntityUpdateRollback(context, originalSnapshot, entity.Id, "TestEntity");
        rollback.Description.Should().Contain("Restore original TestEntity");
        rollback.Priority.Should().Be(7);

        await rollback.ExecuteRollbackAsync(TestContext.Current.CancellationToken);

        var restored = await context.TestEntities.FindAsync([entity.Id], TestContext.Current.CancellationToken);
        restored.Should().NotBeNull();
        restored!.Name.Should().Be("original");
    }

    [Fact]
    public async Task CreateEntityUpdateRollback_WhenEntityMissing_NoOp()
    {
        await using var context = CreateContext();
        var originalSnapshot = new TestEntity { Id = Guid.NewGuid(), Name = "original" };

        var rollback = RollbackOperations.CreateEntityUpdateRollback(context, originalSnapshot, originalSnapshot.Id, "TestEntity");

        await rollback.ExecuteRollbackAsync(TestContext.Current.CancellationToken);

        var restored = await context.TestEntities.FindAsync([originalSnapshot.Id], TestContext.Current.CancellationToken);
        restored.Should().BeNull();
    }

    [Fact]
    public async Task CreateFileCreationRollback_DeletesFile()
    {
        var basePath = Path.Combine(Directory.GetCurrentDirectory(), "TestResults", "Temp");
        Directory.CreateDirectory(basePath);
        var filePath = Path.Combine(basePath, $"{Guid.NewGuid()}.txt");
        await File.WriteAllTextAsync(filePath, "content", TestContext.Current.CancellationToken);

        var rollback = RollbackOperations.CreateFileCreationRollback(filePath);
        rollback.Description.Should().Contain("Delete created file");
        rollback.Priority.Should().Be(2);

        await rollback.ExecuteRollbackAsync(TestContext.Current.CancellationToken);

        File.Exists(filePath).Should().BeFalse();
    }

    [Fact]
    public async Task CreateFileCreationRollback_WhenFileMissing_NoOp()
    {
        var basePath = Path.Combine(Directory.GetCurrentDirectory(), "TestResults", "Temp");
        Directory.CreateDirectory(basePath);
        var filePath = Path.Combine(basePath, $"{Guid.NewGuid()}.txt");

        var rollback = RollbackOperations.CreateFileCreationRollback(filePath);

        await rollback.ExecuteRollbackAsync(TestContext.Current.CancellationToken);

        File.Exists(filePath).Should().BeFalse();
    }

    [Fact]
    public async Task CreateFileDeletionRollback_RestoresFile()
    {
        var basePath = Path.Combine(Directory.GetCurrentDirectory(), "TestResults", "Temp");
        Directory.CreateDirectory(basePath);
        var filePath = Path.Combine(basePath, $"{Guid.NewGuid()}.txt");
        var content = "content";
        await File.WriteAllTextAsync(filePath, content, TestContext.Current.CancellationToken);
        var bytes = await File.ReadAllBytesAsync(filePath, TestContext.Current.CancellationToken);
        File.Delete(filePath);

        var rollback = RollbackOperations.CreateFileDeletionRollback(filePath, bytes);
        rollback.Description.Should().Contain("Restore deleted file");
        rollback.Priority.Should().Be(8);

        await rollback.ExecuteRollbackAsync(TestContext.Current.CancellationToken);

        File.Exists(filePath).Should().BeTrue();
        var restored = await File.ReadAllTextAsync(filePath, TestContext.Current.CancellationToken);
        restored.Should().Be(content);
    }

    [Fact]
    public async Task CreateFileDeletionRollback_CreatesDirectoryWhenMissing()
    {
        var basePath = Path.Combine(Directory.GetCurrentDirectory(), "TestResults", "Temp", Guid.NewGuid().ToString("N"));
        var filePath = Path.Combine(basePath, $"{Guid.NewGuid()}.txt");
        var bytes = "content"u8.ToArray();

        var rollback = RollbackOperations.CreateFileDeletionRollback(filePath, bytes);

        await rollback.ExecuteRollbackAsync(TestContext.Current.CancellationToken);

        File.Exists(filePath).Should().BeTrue();
    }

    private static TestDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase($"RollbackOps-{Guid.NewGuid()}")
            .Options;

        return new TestDbContext(options);
    }

    private sealed class TestDbContext(DbContextOptions<TestDbContext> options) : DbContext(options)
    {
        public DbSet<TestEntity> TestEntities => Set<TestEntity>();
    }

    private sealed class TestEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
