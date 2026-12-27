namespace AliArshadPro.ApplicationManager.Domain.Entities;

public class Application : BaseEntity
{
    public string Title { get; set; } = null!;

    public virtual ICollection<Service> Services { get; set; } = new HashSet<Service>();
}