using AliArshadPro.ApplicationManager.Application.Permissions.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Permissions.Queries;

public record GetPermissionQuery(Guid Id) : IQuery<Response<PermissionDto>>
{
    public Guid Id
    {
        get => field;
        init => field = value;
    } = Id;
}