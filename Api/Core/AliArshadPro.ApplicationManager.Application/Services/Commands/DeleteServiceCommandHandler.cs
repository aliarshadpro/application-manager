using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Services.Commands;

public class DeleteServiceCommandHandler(ApplicationDbContext context) : ICommandHandler<DeleteServiceCommand, Response>
{
    public async Task<Response> Handle(DeleteServiceCommand request, CancellationToken cancellationToken)
    {
        var service = await context.Services.FindAsync([request.Id], cancellationToken);

        if (service == null) return Response.Fail($"Service with ID {request.Id} not found.");

        context.Services.Remove(service);
        await context.SaveChangesAsync(cancellationToken);

        return Response.Success($"Service with ID {request.Id} has been deleted successfully.");
    }
}