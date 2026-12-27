using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Services.Commands;

public record DeleteServiceCommand(Guid Id) : ICommand<Response>
{
    public Guid Id
    {
        get => field;
        init => field = value;
    } = Id;
}