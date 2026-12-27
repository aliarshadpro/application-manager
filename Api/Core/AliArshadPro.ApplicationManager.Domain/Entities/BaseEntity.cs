using System.ComponentModel.DataAnnotations;
using AliArshadPro.ApplicationManager.Domain.Common;

namespace AliArshadPro.ApplicationManager.Domain.Entities;

public class BaseEntity : IEntity, ISoftDelete, IActive, ICreationAudited, IModificationAudited
{
    [Key]
    public Guid Id { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public Guid? CreatedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public Guid? ModifiedBy { get; set; }
    public bool IsActive { get; set; } = true;
}