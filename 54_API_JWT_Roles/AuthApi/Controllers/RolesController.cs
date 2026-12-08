using AuthApi.Dtos;
using AuthApi.Entities;
using AuthApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = RoleNames.Admin)]
public class RolesController(IRoleService roles) : ControllerBase
{
    [HttpGet]
    [Authorize] // переглядати ролі може будь-який авторизований користувач
    public Task<List<RoleDto>> GetAll() => roles.GetAllAsync();

    [HttpGet("{id:int}")]
    [Authorize]
    public Task<RoleDto> Get(int id) => roles.GetByIdAsync(id);

    [HttpPost]
    public async Task<ActionResult<RoleDto>> Create(RoleRequest request)
    {
        var role = await roles.CreateAsync(request);
        return CreatedAtAction(nameof(Get), new { id = role.Id }, role);
    }

    [HttpPut("{id:int}")]
    public Task<RoleDto> Update(int id, RoleRequest request) => roles.UpdateAsync(id, request);

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await roles.DeleteAsync(id);
        return NoContent();
    }
}
