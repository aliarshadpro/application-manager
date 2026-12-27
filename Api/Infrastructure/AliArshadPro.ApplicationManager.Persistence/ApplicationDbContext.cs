using System.Linq.Expressions;
using System.Reflection;
using System.Transactions;
using AliArshadPro.ApplicationManager.Common.Interfaces.Authentication;
using AliArshadPro.ApplicationManager.Common.Interfaces.Transaction;
using AliArshadPro.ApplicationManager.Domain.Common;
using AliArshadPro.ApplicationManager.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.DependencyInjection;

namespace AliArshadPro.ApplicationManager.Persistence;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>,
        ITransactionService
{
    private readonly ICurrentUserService _currentUserService;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IServiceProvider? provider = null) :
        base(options)
    {
        if (provider != null)
        {
            using var scope = provider.CreateScope();
            _currentUserService = scope.ServiceProvider.GetRequiredService<ICurrentUserService>();
        }
        else
        {
            _currentUserService = new NullCurrentUserService();
        }
    }

    protected virtual bool IsSoftDeleteFilterEnabled => true;
    private static readonly MethodInfo ConfigureGlobalFiltersMethodInfo =
        typeof(ApplicationDbContext).GetMethod(nameof(ConfigureGlobalFilters), BindingFlags.Instance | BindingFlags.NonPublic)
        ?? throw new InvalidOperationException("ConfigureGlobalFilters method not found.");
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
    {
        foreach (var entry in ChangeTracker.Entries().ToList())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    SetCreationAuditProperties(entry.Entity, _currentUserService.UserId);
                    break;

                case EntityState.Modified:
                    SetModificationAuditProperties(entry.Entity, _currentUserService.UserId);
                    break;

                case EntityState.Deleted:
                    CancelDeletionForSoftDelete(entry);
                    SetModificationAuditProperties(entry.Entity, _currentUserService.UserId);
                    break;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }


    private static void SetCreationAuditProperties(object entityAsObj, Guid? userId)
    {
        var entityWithCreationTime = entityAsObj as IHasCreationTime;
        if (entityWithCreationTime == null)
        {
            //Object does not implement IHasCreationTime
            return;
        }

        if (entityWithCreationTime.CreatedDate == default)
        {
            entityWithCreationTime.CreatedDate = DateTime.UtcNow;
        }

        if (!(entityAsObj is ICreationAudited))
        {
            //Object does not implement ICreationAudited
            return;
        }

        if (userId == null)
        {
            //Unknown user
            return;
        }

        if (entityAsObj is not ICreationAudited entity)
        {
            return;
        }

        if (entity.CreatedBy != null)
        {
            //CreatorUserId is already set
            return;
        }

        //Finally, set CreatorUserId!
        entity.CreatedBy = userId;
    }


    private static void SetModificationAuditProperties(object entityAsObj, Guid userId)
    {
        if (entityAsObj is IHasModificationTime modificationTime)
        {
            modificationTime.ModifiedDate = DateTime.UtcNow;
        }

        if (entityAsObj is not IModificationAudited)
        {
            //Entity does not implement IModificationAudited
            return;
        }

        //Finally, set LastModifierUserId!
        if (entityAsObj is IModificationAudited entity) entity.ModifiedBy = userId;
    }

    private static void CancelDeletionForSoftDelete(EntityEntry entry)
    {
        if (entry.Entity is not ISoftDelete)
        {
            return;
        }

        entry.Reload();
        entry.State = EntityState.Modified;
        if (entry.Entity is ISoftDelete softDelete)
        {
            softDelete.IsDeleted = true;
        }
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(builder);

        builder.UseOpenIddict();

        foreach (var entityType in builder.Model.GetEntityTypes())
        {
            ConfigureGlobalFiltersMethodInfo
                .MakeGenericMethod(entityType.ClrType)
                .Invoke(this, [builder, entityType]);
        }

        builder.Entity<Tenant>()
            .OwnsOne(t => t.Configurations, nav =>
            {
                nav.ToJson();
            });

        builder.Entity<Application>()
            .HasIndex(a => a.Title)
            .IsUnique()
            .HasDatabaseName("IX_Application_Title");
    }


    private void ConfigureGlobalFilters<TEntity>(ModelBuilder modelBuilder, IMutableEntityType entityType)
        where TEntity : class
    {
        if (entityType.BaseType == null && ShouldFilterEntity<TEntity>(entityType))
        {
            var filterExpression = CreateFilterExpression<TEntity>();
            modelBuilder.Entity<TEntity>().HasQueryFilter(filterExpression);
        }
    }

    private static bool ShouldFilterEntity<TEntity>(IMutableEntityType entityType) where TEntity : class
    {
        if (typeof(ISoftDelete).IsAssignableFrom(typeof(TEntity)))
        {
            return true;
        }

        return false;
    }
    private Expression<Func<TEntity, bool>> CreateFilterExpression<TEntity>()
        where TEntity : class
    {
        Expression<Func<TEntity, bool>>? expression = null;

        if (typeof(ISoftDelete).IsAssignableFrom(typeof(TEntity)))
        {
            Expression<Func<TEntity, bool>> softDeleteFilter =
                e => !IsSoftDeleteFilterEnabled || (e as ISoftDelete) == null || !(e as ISoftDelete)!.IsDeleted;
            expression = expression == null ? softDeleteFilter : CombineExpressions(expression, softDeleteFilter);
        }

        return expression ?? (_ => true);
    }

    private static Expression<Func<T, bool>> CombineExpressions<T>(Expression<Func<T, bool>>? expression1, Expression<Func<T, bool>>? expression2)
    {
        return ExpressionCombiner.Combine(expression1, expression2);
    }

    private sealed class NullCurrentUserService : ICurrentUserService
    {
        public Guid UserId => Guid.Empty;
        public bool IsAuthenticated => false;
    }

    public TransactionScope CreateAsyncTransactionScope(IsolationLevel isolationLevel = IsolationLevel.ReadCommitted)
    {
        var transactionOptions = new TransactionOptions
        {
            IsolationLevel = isolationLevel,
            Timeout = TransactionManager.MaximumTimeout
        };
        return new TransactionScope(TransactionScopeOption.Required, transactionOptions, TransactionScopeAsyncFlowOption.Enabled);
    }

    #region Entities

    public DbSet<Application> Applications { get; set; } = null!;
    public DbSet<Permission> Permissions { get; set; } = null!;
    public DbSet<Service> Services { get; set; } = null!;
    public DbSet<Cluster> Clusters { get; set; } = null!;
    public DbSet<Route> Routes { get; set; } = null!;
    public DbSet<SubscriptionPlan> SubscriptionPlans { get; set; } = null!;
    public DbSet<Tenant> Tenants { get; set; } = null!;
    public DbSet<TenantSubscription> TenantSubscriptions { get; set; } = null!;
    

    #endregion
}
