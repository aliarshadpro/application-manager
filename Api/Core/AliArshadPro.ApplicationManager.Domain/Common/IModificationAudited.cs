namespace AliArshadPro.ApplicationManager.Domain.Common;

public interface IModificationAudited : IHasModificationTime
{
    /// <summary>
    /// Last modifier user for this entity.
    /// </summary>
    Guid? ModifiedBy { get; set; }
}