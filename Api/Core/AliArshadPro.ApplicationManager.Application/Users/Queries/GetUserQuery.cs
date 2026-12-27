using AliArshadPro.ApplicationManager.Application.Users.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Users.Queries;

public record GetUserQuery(Guid Id) : IQuery<Response<UserDto>>
{
    public Guid Id
    {
        get => field;
        init => field = value;
    } = Id;
}