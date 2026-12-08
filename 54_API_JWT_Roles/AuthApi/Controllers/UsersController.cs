using AuthApi.Dtos;
using AuthApi.Entities;
using AuthApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = RoleNames.Admin)]
public class UsersController(IUserService users) : ControllerBase
{
    [HttpGet]
    public Task<List<UserDto>> GetAll() => users.GetAllAsync();

    [HttpGet("{id:int}")]
    public Task<UserDto> Get(int id) => users.GetByIdAsync(id);

    [HttpPost("{id:int}/roles/{roleName}")]
    public Task<UserDto> AddRole(int id, string roleName) => users.AddRoleAsync(id, roleName);

    [HttpDelete("{id:int}/roles/{roleName}")]
    public Task<UserDto> RemoveRole(int id, string roleName) => users.RemoveRoleAsync(id, roleName);
}
