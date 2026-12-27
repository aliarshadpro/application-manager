using System.ComponentModel;

namespace AliArshadPro.ApplicationManager.Domain.Common;

public interface IActive
{
    [DefaultValue(true)]
    bool IsActive { get; set; }
}