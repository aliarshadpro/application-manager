namespace AliArshadPro.ApplicationManager.Domain.Common;

public interface ICreationAudited : IHasCreationTime
{
    /// <summary>
    /// Id of the creator user of this entity.
    /// </summary>
    Guid? CreatedBy { get; set; }
}