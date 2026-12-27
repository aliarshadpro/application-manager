using AliArshadPro.ApplicationManager.Application.Applications.Dto;
using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Applications.Commands;

public class UpdateApplicationCommandHandler(ApplicationDbContext context, ApplicationMapper applicationMapper)
    : ICommandHandler<UpdateApplicationCommand, Response<ApplicationDto>>
{
    public async Task<Response<ApplicationDto>> Handle(UpdateApplicationCommand request, CancellationToken cancellationToken)
    {
        var application = await context.Applications.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == request.UpdateApplication.Id, cancellationToken);
        
        if (application == null)
        {
            return Response<ApplicationDto>.Fail("Application not found");
        }
        var updated = applicationMapper.UpdateApplicationRequestToApplication(request.UpdateApplication);
        context.Applications.Update(updated);

        await context.SaveChangesAsync(cancellationToken);
        return Response<ApplicationDto>.Success(applicationMapper.ApplicationToApplicationDto(updated));
    }
}