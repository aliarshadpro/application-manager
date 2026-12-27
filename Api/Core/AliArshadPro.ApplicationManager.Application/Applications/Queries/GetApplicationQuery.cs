using AliArshadPro.ApplicationManager.Application.Applications.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Applications.Queries;

public record GetApplicationQuery(Guid Id) : IQuery<Response<ApplicationDto>>
{
    public Guid Id
    {
        get => field;
        init => field = value;
    } = Id;
}