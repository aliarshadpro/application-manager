using AliArshadPro.ApplicationManager.Application.Applications.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Applications.Commands;

public record UpdateApplicationCommand(UpdateApplicationRequest UpdateApplication) : ICommand<Response<ApplicationDto>>
{
    public UpdateApplicationRequest UpdateApplication
    {
        get => field;
        init => field = value;
    } = UpdateApplication;
}