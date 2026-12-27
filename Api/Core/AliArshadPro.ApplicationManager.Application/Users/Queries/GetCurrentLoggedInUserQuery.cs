using AliArshadPro.ApplicationManager.Application.Users.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Users.Queries;

public record GetCurrentLoggedInUserQuery : IQuery<Response<CurrentUserDto>>;