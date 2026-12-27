using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Proxy.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Proxy.Queries;

public sealed class GetProxyClustersQueryHandler(ApplicationDbContext db, ClusterMapper clusterMapper)
    : IQueryHandler<GetProxyClustersQuery, Response<List<ClusterDto>>>
{
    public async Task<Response<List<ClusterDto>>> Handle(GetProxyClustersQuery request, CancellationToken cancellationToken)
    {
        var clusters = await db.Clusters.AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);
        var dtos = clusters.Select(clusterMapper.ClusterToClusterDto).ToList();
        return Response<List<ClusterDto>>.Success(dtos);
    }
}