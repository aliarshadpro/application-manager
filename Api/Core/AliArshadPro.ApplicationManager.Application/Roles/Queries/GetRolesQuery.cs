using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Application.Roles.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Requests;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Roles.Queries;

public record GetRolesQuery(Request PagedRequest) : IQuery<Response<PagedResponse<RoleDto>>>
{
    public Request PagedRequest
    {
        get => field;
        init => field = value;
    } = PagedRequest;
}