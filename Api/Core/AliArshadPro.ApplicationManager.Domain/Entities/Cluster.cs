namespace AliArshadPro.ApplicationManager.Domain.Entities;

public class Cluster : BaseEntity
{
    public string Name { get; set; } = null!;

    public string DestinationAddress { get; set; } = null!;

    public string? SwaggerPrefixPath { get; set; }

    public string? SwaggerMetadataPath { get; set; }

    public bool ExposeSwagger { get; set; } = true;

    public virtual ICollection<Route> Routes { get; set; } = new HashSet<Route>();
}
