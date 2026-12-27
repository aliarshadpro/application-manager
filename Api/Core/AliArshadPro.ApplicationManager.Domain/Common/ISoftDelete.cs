
using System.ComponentModel;

namespace AliArshadPro.ApplicationManager.Domain.Common;

public interface ISoftDelete
{
    [DefaultValue(false)]
    bool IsDeleted { get; set; }
}