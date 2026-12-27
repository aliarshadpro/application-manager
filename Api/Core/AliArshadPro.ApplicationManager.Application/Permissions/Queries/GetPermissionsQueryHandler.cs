using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Permissions.Dto;
using AliArshadPro.ApplicationManager.Common.Extensions;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Permissions.Queries;

public class GetPermissionsQueryHandler(ApplicationDbContext context, PermissionMapper permissionMapper)
    : IQueryHandler<GetPermissionsQuery, Response<PagedResponse<PermissionDto>>>
{
    public async Task<Response<PagedResponse<PermissionDto>>> Handle(GetPermissionsQuery request, CancellationToken cancellationToken)
    {
        var permissions = from s in context.Permissions.AsNoTracking() select s;

        if (!string.IsNullOrWhiteSpace(request.PagedRequest.Search))
        {
            permissions = permissions.Where(s => s.Name.Contains(request.PagedRequest.Search));
        }

        var result = await permissions
            .OrderByDescending(s => s.CreatedDate)
            .PageBy(request.PagedRequest.PageNumber, request.PagedRequest.PageSize)
            .ToListAsync(cancellationToken);
        
        var mappedResult = result.Select(permissionMapper.PermissionToPermissionDto).ToList();
        
        return Response<PagedResponse<PermissionDto>>.Success(new PagedResponse<PermissionDto>
        {
            Data = mappedResult,
            TotalRecords = await permissions.CountAsync(cancellationToken)
        });
    }
}
