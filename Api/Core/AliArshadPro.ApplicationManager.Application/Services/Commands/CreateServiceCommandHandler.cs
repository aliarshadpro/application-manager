using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Services.Commands;

public class CreateServiceCommandHandler(ApplicationDbContext context, ServiceMapper serviceMapper) : ICommandHandler<CreateServiceCommand, Response>
{
    public async Task<Response> Handle(CreateServiceCommand request, CancellationToken cancellationToken)
    {
        var service = serviceMapper.CreateServiceRequestToService(request.CreateService);
        await context.Services.AddAsync(service, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return Response.Success($"Service {service.Title} created successfully.");
    }
}