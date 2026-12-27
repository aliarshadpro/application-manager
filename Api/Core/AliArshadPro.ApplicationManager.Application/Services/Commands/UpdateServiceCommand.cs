using AliArshadPro.ApplicationManager.Application.Services.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Services.Commands;

public record UpdateServiceCommand(UpdateServiceRequest UpdateService) : ICommand<Response<ServiceDto>>
{
    public UpdateServiceRequest UpdateService
    {
        get => field;
        init => field = value;
    } = UpdateService;
}