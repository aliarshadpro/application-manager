using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Common.Queries;

public record GetPermissionsLookupQuery(Guid? ServiceId = null) : IQuery<Response<List<LookupDto>>>
{
    public Guid? ServiceId
    {
        get => field;
        init => field = value;
    } = ServiceId;
}