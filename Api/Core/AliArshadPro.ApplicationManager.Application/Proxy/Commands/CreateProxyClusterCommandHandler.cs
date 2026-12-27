using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Proxy.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Proxy.Commands;

public sealed class CreateProxyClusterCommandHandler(ApplicationDbContext db, ClusterMapper clusterMapper)
    : ICommandHandler<CreateProxyClusterCommand, Response<ClusterDto>>
{
    public async Task<Response<ClusterDto>> Handle(CreateProxyClusterCommand request, CancellationToken cancellationToken)
    {
        var name = request.Request.Name?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(name)) return Response<ClusterDto>.Fail("Name is required.");

        var exists = await db.Clusters.AnyAsync(c => c.Name == name, cancellationToken);
        if (exists) return Response<ClusterDto>.Fail($"Cluster with name '{name}' already exists.");

        var entity = clusterMapper.CreateClusterRequestToCluster(request.Request);

        await db.Clusters.AddAsync(entity, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        return Response<ClusterDto>.Success(clusterMapper.ClusterToClusterDto(entity));
    }
}