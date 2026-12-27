using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Common.Queries;

public record GetServicesLookupQuery(Guid? ApplicationId = null) : IQuery<Response<List<LookupDto>>>
{
    public Guid? ApplicationId
    {
        get => field;
        init => field = value;
    } = ApplicationId;
}