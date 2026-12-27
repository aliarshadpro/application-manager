using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Common.Queries;

public sealed record GetGroupedPermissionsLookupQuery(bool ShouldIncludeManager) : IQuery<Response<List<GroupedPermissionsLookupDto>>>
{
    public bool ShouldIncludeManager
    {
        get => field;
        init => field = value;
    } = ShouldIncludeManager;
}