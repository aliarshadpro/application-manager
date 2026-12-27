using AliArshadPro.ApplicationManager.Application.Proxy.Dto;
using Cluster = AliArshadPro.ApplicationManager.Domain.Entities.Cluster;

namespace AliArshadPro.ApplicationManager.Application.Mappings;

[Mapper(UseDeepCloning = true)]
public partial class ClusterMapper
{
    [MapperIgnoreSource(nameof(Cluster.Routes))]
    [MapperIgnoreSource(nameof(Cluster.CreatedDate))]
    [MapperIgnoreSource(nameof(Cluster.CreatedBy))]
    [MapperIgnoreSource(nameof(Cluster.ModifiedDate))]
    [MapperIgnoreSource(nameof(Cluster.ModifiedBy))]
    public partial ClusterDto ClusterToClusterDto(Cluster cluster);

    [MapperIgnoreTarget(nameof(Cluster.Routes))]
    [MapperIgnoreTarget(nameof(Cluster.CreatedDate))]
    [MapperIgnoreTarget(nameof(Cluster.CreatedBy))]
    [MapperIgnoreTarget(nameof(Cluster.ModifiedDate))]
    [MapperIgnoreTarget(nameof(Cluster.ModifiedBy))]
    public partial Cluster ClusterDtoToClusterDto(ClusterDto clusterDto);

    [MapperIgnoreTarget(nameof(Cluster.Id))]
    [MapperIgnoreTarget(nameof(Cluster.IsActive))]
    [MapperIgnoreTarget(nameof(Cluster.IsDeleted))]
    [MapperIgnoreTarget(nameof(Cluster.Routes))]
    [MapperIgnoreTarget(nameof(Cluster.CreatedDate))]
    [MapperIgnoreTarget(nameof(Cluster.CreatedBy))]
    [MapperIgnoreTarget(nameof(Cluster.ModifiedDate))]
    [MapperIgnoreTarget(nameof(Cluster.ModifiedBy))]
    public partial Cluster CreateClusterRequestToCluster(CreateClusterRequest createClusterRequest);

    [MapperIgnoreTarget(nameof(Cluster.IsActive))]
    [MapperIgnoreTarget(nameof(Cluster.IsDeleted))]
    [MapperIgnoreTarget(nameof(Cluster.Routes))]
    [MapperIgnoreTarget(nameof(Cluster.CreatedDate))]
    [MapperIgnoreTarget(nameof(Cluster.CreatedBy))]
    [MapperIgnoreTarget(nameof(Cluster.ModifiedDate))]
    [MapperIgnoreTarget(nameof(Cluster.ModifiedBy))]
    public partial Cluster UpdateClusterRequestToCluster(UpdateClusterRequest updateClusterRequest);
}
