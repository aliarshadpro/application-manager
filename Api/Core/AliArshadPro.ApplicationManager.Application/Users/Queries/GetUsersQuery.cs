using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Application.Users.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Requests;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Users.Queries;

public record GetUsersQuery(Request Request) : IQuery<Response<PagedResponse<UserDto>>>
{
    public Request Request
    {
        get => field;
        init => field = value;
    } = Request;
}