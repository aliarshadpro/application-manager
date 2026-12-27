using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Proxy.Commands;

public sealed class DeleteProxyClusterCommandHandler(ApplicationDbContext db)
    : ICommandHandler<DeleteProxyClusterCommand, Response>
{
    public async Task<Response> Handle(DeleteProxyClusterCommand request, CancellationToken cancellationToken)
    {
        var entity = await db.Clusters.SingleOrDefaultAsync(c => c.Id == request.Id, cancellationToken);
        if (entity is null) return Response.Fail("Not found");
        db.Clusters.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return Response.Success("Deleted");
    }
}