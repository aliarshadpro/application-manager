namespace AliArshadPro.ApplicationManager.Domain.Common;

public interface IHasModificationTime
{
    DateTime? ModifiedDate { get; set; }
}