using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Proxy.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Proxy.Queries;

public sealed class GetProxyClusterQueryHandler(ApplicationDbContext db, ClusterMapper clusterMapper)
    : IQueryHandler<GetProxyClusterQuery, Response<ClusterDto>>
{
    public async Task<Response<ClusterDto>> Handle(GetProxyClusterQuery request, CancellationToken cancellationToken)
    {
        var entity = await db.Clusters.AsNoTracking().SingleOrDefaultAsync(c => c.Id == request.Id, cancellationToken);
        if (entity is null) return Response<ClusterDto>.Fail("Cluster not found.");
        return Response<ClusterDto>.Success(clusterMapper.ClusterToClusterDto(entity));
    }
}