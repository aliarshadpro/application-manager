using AliArshadPro.ApplicationManager.Application.Applications.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Applications.Commands;

public record CreateApplicationCommand(CreateApplicationRequest CreateApplication) : ICommand<Response>
{
    public CreateApplicationRequest CreateApplication
    {
        get => field;
        init => field = value;
    } = CreateApplication;
}