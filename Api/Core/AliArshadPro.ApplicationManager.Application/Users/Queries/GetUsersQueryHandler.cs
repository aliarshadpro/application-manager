using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Users.Dto;
using AliArshadPro.ApplicationManager.Common.Extensions;
using AliArshadPro.ApplicationManager.Common.Interfaces.Tenant;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Domain.Entities;

namespace AliArshadPro.ApplicationManager.Application.Users.Queries;

public class GetUsersQueryHandler(
    UserManager<ApplicationUser> userManager,
    ITenantService tenantService,
    UserMapper userMapper)
    : IQueryHandler<GetUsersQuery, Response<PagedResponse<UserDto>>>
{
    public async Task<Response<PagedResponse<UserDto>>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        var currentTenant = tenantService.TenantId;
        var users = userManager.Users.Where(user => user.TenantId.Equals(currentTenant));

        if (!string.IsNullOrEmpty(request.Request.Search))
        {
            users = users.Where(u => (u.UserName != null && u.UserName.Contains(request.Request.Search)) ||
                                   (u.Email != null && u.Email.Contains(request.Request.Search)) ||
                                   (u.FirstName != null && u.FirstName.Contains(request.Request.Search)) ||
                                   (u.LastName != null && u.LastName.Contains(request.Request.Search)));
        }

        var totalCount = await users.CountAsync(cancellationToken);

        var result = await users
            .OrderByDescending(u => u.CreatedDate)
            .PageBy(request.Request.PageNumber, request.Request.PageSize)
            .ToListAsync(cancellationToken);

        var mappedResult = result.Select(userMapper.ApplicationUserToUserDto).ToList();

        return Response<PagedResponse<UserDto>>.Success(new PagedResponse<UserDto>
        {
            Data = mappedResult,
            TotalRecords = totalCount
        });
    }
}

