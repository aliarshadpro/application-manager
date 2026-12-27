using AliArshadPro.ApplicationManager.Application.Tenants.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Tenants.Commands;

public record UpdateTenantCommand(UpdateTenantRequest UpdateTenant) : ICommand<Response<TenantDto>>
{
    public UpdateTenantRequest UpdateTenant
    {
        get => field;
        init => field = value;
    } = UpdateTenant;
}