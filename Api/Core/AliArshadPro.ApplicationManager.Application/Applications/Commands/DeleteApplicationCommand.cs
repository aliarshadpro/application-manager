using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Applications.Commands;

public record DeleteApplicationCommand(Guid Id) : ICommand<Response>
{
    public Guid Id
    {
        get => field;
        init => field = value;
    } = Id;
}