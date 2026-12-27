using AliArshadPro.ApplicationManager.Application.Services.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Services.Queries;

public record GetServiceQuery(Guid Id) : IQuery<Response<ServiceDto>>
{
    public Guid Id
    {
        get => field;
        init => field = value;
    } = Id;
}