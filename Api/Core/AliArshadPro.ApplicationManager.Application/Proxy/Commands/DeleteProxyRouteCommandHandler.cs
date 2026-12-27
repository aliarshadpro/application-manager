using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Proxy.Commands;

public sealed class DeleteProxyRouteCommandHandler(ApplicationDbContext db)
    : ICommandHandler<DeleteProxyRouteCommand, Response>
{
    public async Task<Response> Handle(DeleteProxyRouteCommand request, CancellationToken cancellationToken)
    {
        var entity = await db.Routes.SingleOrDefaultAsync(r => r.Id == request.Id, cancellationToken);
        if (entity is null) return Response.Fail("Not found");
        db.Routes.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return Response.Success("Deleted");
    }
}