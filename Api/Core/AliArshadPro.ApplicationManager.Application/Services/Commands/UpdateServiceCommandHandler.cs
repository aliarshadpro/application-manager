using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Services.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Services.Commands;

public class UpdateServiceCommandHandler(ApplicationDbContext context, ServiceMapper serviceMapper)
    : ICommandHandler<UpdateServiceCommand, Response<ServiceDto>>
{
    public async Task<Response<ServiceDto>> Handle(UpdateServiceCommand request, CancellationToken cancellationToken)
    {
        var service = await context.Services.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == request.UpdateService.Id, cancellationToken);
        
        if (service == null)
        {
            return Response<ServiceDto>.Fail("Service not found");
        }
        var updated = serviceMapper.UpdateServiceRequestToService(request.UpdateService);
        context.Services.Update(updated);

        await context.SaveChangesAsync(cancellationToken);
        return Response<ServiceDto>.Success(serviceMapper.ServiceToServiceDto(updated));
    }
}