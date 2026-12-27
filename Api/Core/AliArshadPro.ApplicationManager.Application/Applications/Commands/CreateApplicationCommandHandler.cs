using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Applications.Commands;

public class CreateApplicationCommandHandler(ApplicationDbContext context, ApplicationMapper applicationMapper)
    : ICommandHandler<CreateApplicationCommand, Response>
{
    public async Task<Response> Handle(CreateApplicationCommand request, CancellationToken cancellationToken)
    {
        var application = applicationMapper.CreateApplicationRequestToApplication(request.CreateApplication);
        await context.Applications.AddAsync(application, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return Response.Success($"Application {application.Title} created successfully.");
    }
}