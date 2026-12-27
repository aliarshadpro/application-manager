using AliArshadPro.ApplicationManager.Application.Tenants.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Tenants.Commands;

public record CreateTenantCommand(CreateTenantRequest CreateTenant) : ICommand<Response>
{
    public CreateTenantRequest CreateTenant
    {
        get => field;
        init => field = value;
    } = CreateTenant;
}