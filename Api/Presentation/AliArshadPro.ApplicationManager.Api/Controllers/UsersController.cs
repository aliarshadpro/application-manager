using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Application.Users.Commands;
using AliArshadPro.ApplicationManager.Application.Users.Dto;
using AliArshadPro.ApplicationManager.Application.Users.Queries;
using AliArshadPro.ApplicationManager.Common.Models.Requests;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Identity.Permissions;

namespace AliArshadPro.ApplicationManager.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public sealed class UsersController(IMediator mediator) : ControllerBase
{
    [HttpGet("Me")]
    [ProducesResponseType(typeof(Response<CurrentUserDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CurrentLoggedInUser(CancellationToken cancellationToken)
    {
        return Ok(await mediator.SendQueryAsync<GetCurrentLoggedInUserQuery, Response<CurrentUserDto>>(new GetCurrentLoggedInUserQuery(), cancellationToken));
    }

    [HttpGet("debug-auth")]
    [ProducesResponseType(typeof(Response<object>), StatusCodes.Status200OK)]
    public IActionResult DebugAuth()
    {
        var authHeader = Request.Headers["Authorization"].FirstOrDefault();
        var isAuthenticated = User.Identity?.IsAuthenticated ?? false;
        var userName = User.Identity?.Name;
        var userId = User.FindFirst("sub")?.Value;
        var claims = User.Claims.Select(c => new { c.Type, c.Value }).ToList();

        return Ok(new Response<dynamic>
        {
            Result = new
            {
                AuthHeader = authHeader,
                IsAuthenticated = isAuthenticated,
                UserName = userName,
                UserId = userId,
                Claims = claims
            },
            IsSuccess = true
        });
    }

    [HttpGet]
    [Authorize(Policy = ApplicationUserPermissions.List)]
    [ProducesResponseType(typeof(Response<PagedResponse<UserDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetUsers([FromQuery] Request pagedRequest, CancellationToken cancellationToken)
    {
        return Ok(await mediator.SendQueryAsync<GetUsersQuery, Response<PagedResponse<UserDto>>>(new GetUsersQuery(pagedRequest), cancellationToken));
    }

    [HttpGet("{id}")]
    [Authorize(Policy = ApplicationUserPermissions.View)]
    [ProducesResponseType(typeof(Response<UserDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetUser(Guid id, CancellationToken cancellationToken)
    {
        var response = await mediator.SendQueryAsync<GetUserQuery, Response<UserDto>>(new GetUserQuery(id), cancellationToken);
        if (!response.IsSuccess) return NotFound(response);
        return Ok(response);
    }

    [HttpPost]
    [Authorize(Policy = ApplicationUserPermissions.Create)]
    [ProducesResponseType(typeof(Response<UserDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Response), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request,
        CancellationToken cancellationToken)
    {
        return CreatedAtAction(nameof(GetUsers),
            await mediator.SendCommandAsync<CreateUserCommandWithRollback, Response<UserDto>>(new CreateUserCommandWithRollback(request), cancellationToken));
    }

    [HttpPut("{id}")]
    [Authorize(Policy = ApplicationUserPermissions.Edit)]
    [ProducesResponseType(typeof(Response<UserDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Response), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UpdateUserRequest request,
        CancellationToken cancellationToken)
    {
        if (id != request.Id)
        {
            return BadRequest("Id is not valid.");
        }

        return Ok(await mediator.SendCommandAsync<UpdateUserCommandWithRollback, Response<UserDto>>(new UpdateUserCommandWithRollback(request), cancellationToken));
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = ApplicationUserPermissions.Delete)]
    [ProducesResponseType(typeof(Response), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteUser(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await mediator.SendCommandAsync<DeleteUserCommand, Response>(new DeleteUserCommand(id), cancellationToken));
    }
}
