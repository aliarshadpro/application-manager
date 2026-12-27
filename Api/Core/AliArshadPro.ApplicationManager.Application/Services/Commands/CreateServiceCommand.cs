using AliArshadPro.ApplicationManager.Application.Services.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Services.Commands;

public record CreateServiceCommand(CreateServiceRequest CreateService) : ICommand<Response>
{
    public CreateServiceRequest CreateService
    {
        get => field;
        init => field = value;
    } = CreateService;
}