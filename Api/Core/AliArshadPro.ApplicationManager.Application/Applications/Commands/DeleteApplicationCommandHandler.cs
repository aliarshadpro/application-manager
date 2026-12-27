using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Applications.Commands;

public class DeleteApplicationCommandHandler(ApplicationDbContext context)
    : ICommandHandler<DeleteApplicationCommand, Response>
{
    public async Task<Response> Handle(DeleteApplicationCommand request, CancellationToken cancellationToken)
    {
        var application = await context.Applications
            .SingleOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
        
        if (application == null)
        {
            return Response.Fail("Application not found");
        }

        context.Applications.Remove(application);
        await context.SaveChangesAsync(cancellationToken);
        
        return Response.Success($"Application {application.Title} deleted successfully");
    }
}