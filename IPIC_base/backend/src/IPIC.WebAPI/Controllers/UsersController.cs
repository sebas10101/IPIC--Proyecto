using IPIC.Application.DTOs;
using IPIC.Application.Users.CreateUser;
using IPIC.Application.Users.ListRoles;
using IPIC.Application.Users.ListUsers;
using IPIC.Application.Users.SetUserActive;
using IPIC.Domain.Rules;
using IPIC.WebAPI.Extensions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IPIC.WebAPI.Controllers;

[ApiController]
[Route("api/v1/users")]
[Authorize(Roles = RoleNames.Administrativo)]
public sealed class UsersController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] string? search, [FromQuery] string? role, [FromQuery] bool? isActive, CancellationToken ct) =>
        Ok(await sender.Send(new ListUsersQuery(search, role, isActive), ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserCommand command, CancellationToken ct) =>
        CreatedUser(await sender.Send(command, ct));

    [HttpPatch("{id:int}/active")]
    public async Task<IActionResult> SetActive(int id, [FromBody] SetUserActiveCommand command, CancellationToken ct) =>
        Ok(await sender.Send(command with { Id = id, ActingUsername = User.Username() }, ct));

    [HttpGet("/api/v1/roles")]
    public async Task<IActionResult> Roles(CancellationToken ct) =>
        Ok(await sender.Send(new ListRolesQuery(), ct));

    private CreatedResult CreatedUser(UserDto user) => Created($"/api/v1/users/{user.Id}", user);
}
