using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Proxy.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Proxy.Commands;

public sealed class UpdateProxyClusterCommandHandler(ApplicationDbContext db, ClusterMapper clusterMapper)
    : ICommandHandler<UpdateProxyClusterCommand, Response<ClusterDto>>
{
    public async Task<Response<ClusterDto>> Handle(UpdateProxyClusterCommand request, CancellationToken cancellationToken)
    {
        var entity = await db.Clusters.SingleOrDefaultAsync(c => c.Id == request.Id, cancellationToken);
        if (entity is null) return Response<ClusterDto>.Fail("Not found");

        //var name = request.Request.Name?.Trim() ?? string.Empty;
        //if (string.IsNullOrWhiteSpace(name)) return Response<ClusterDto>.Fail("Name is required.");

        //var duplicate = await db.Clusters.AnyAsync(c => c.Id != request.Id && c.Name == name, cancellationToken);
        //if (duplicate) return Response<ClusterDto>.Fail($"Cluster with name '{name}' already exists.");

        //entity.Name = name;
        //entity.DestinationAddress = request.Request.DestinationAddress.Trim();
        //entity.SwaggerPrefixPath = request.Request.SwaggerPrefixPath;
        //entity.SwaggerMetadataPath = request.Request.SwaggerMetadataPath;
        //entity.ExposeSwagger = request.Request.ExposeSwagger;
        //entity.IsActive = true;
        //entity.IsDeleted = false;

        entity = clusterMapper.UpdateClusterRequestToCluster(request.Request);

        await db.SaveChangesAsync(cancellationToken);
        return Response<ClusterDto>.Success(clusterMapper.ClusterToClusterDto(entity));
    }
}