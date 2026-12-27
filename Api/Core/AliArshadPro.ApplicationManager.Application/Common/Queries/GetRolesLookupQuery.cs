using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Common.Queries;

public record GetRolesLookupQuery(Guid? TenantId = null) : IQuery<Response<List<LookupDto>>>
{
    public Guid? TenantId
    {
        get => field;
        init => field = value;
    } = TenantId;
}