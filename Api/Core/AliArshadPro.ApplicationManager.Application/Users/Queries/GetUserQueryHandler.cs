using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Users.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Domain.Entities;

namespace AliArshadPro.ApplicationManager.Application.Users.Queries;

public class GetUserQueryHandler(UserManager<ApplicationUser> userManager,
    RoleManager<ApplicationRole> roleManager,
    UserMapper userMapper,
    RoleMapper roleMapper,
    PermissionMapper permissionMapper)
    : IQueryHandler<GetUserQuery, Response<UserDto>>
{
    public async Task<Response<UserDto>> Handle(GetUserQuery request, CancellationToken cancellationToken)
    {
        var user = await userManager.Users
            .Include(x => x.Permissions)
            .SingleOrDefaultAsync(user => user.Id.Equals(request.Id), cancellationToken);

        if (user == null)
        {
            return new Response<UserDto>
            {
                IsSuccess = false,
                Message = "User not found"
            };
        }

        var userDto = userMapper.ApplicationUserToUserDto(user);

        // Get role names for the user
        var roleNames = await userManager.GetRolesAsync(user);

        // Fetch the actual role entities with their details
        var roles = await roleManager.Roles
            .Where(r => roleNames.Contains(r.Name ?? string.Empty))
            .ToListAsync(cancellationToken);

        userDto.Roles = roles.Select(roleMapper.ApplicationRoleToRoleDto).ToList();
        userDto.Permissions = user.Permissions.Select(permissionMapper.PermissionToPermissionDto).ToList();

        return Response<UserDto>.Success(userDto);
    }
}

