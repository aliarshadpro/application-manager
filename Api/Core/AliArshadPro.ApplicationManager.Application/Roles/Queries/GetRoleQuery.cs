using AliArshadPro.ApplicationManager.Application.Roles.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Roles.Queries;

public record GetRoleQuery(Guid Id) : IQuery<Response<RoleDto>>
{
    public Guid Id
    {
        get => field;
        init => field = value;
    } = Id;
}