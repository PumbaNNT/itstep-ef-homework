using AuthApi.Dtos;
using AuthApi.Entities;
using AuthApi.Repositories;

namespace AuthApi.Services;

public interface IUserService
{
    Task<List<UserDto>> GetAllAsync();
    Task<UserDto> GetByIdAsync(int id);
    Task<UserDto> AddRoleAsync(int userId, string roleName);
    Task<UserDto> RemoveRoleAsync(int userId, string roleName);
}

public class UserService(IUserRepository users, IRoleRepository roles) : IUserService
{
    public async Task<List<UserDto>> GetAllAsync() =>
        (await users.GetAllAsync()).Select(UserMapper.ToDto).ToList();

    public async Task<UserDto> GetByIdAsync(int id) => UserMapper.ToDto(await GetUser(id));

    public async Task<UserDto> AddRoleAsync(int userId, string roleName)
    {
        var user = await GetUser(userId);
        var role = await roles.GetByNameAsync(roleName) ?? throw new NotFoundException($"Роль \"{roleName}\" не знайдено");
        if (user.Roles.Any(r => r.Id == role.Id)) throw new ConflictException("Користувач уже має цю роль");

        user.Roles.Add(role);
        await users.SaveChangesAsync();
        return UserMapper.ToDto(user);
    }

    public async Task<UserDto> RemoveRoleAsync(int userId, string roleName)
    {
        var user = await GetUser(userId);
        var role = user.Roles.FirstOrDefault(r => r.Name.Equals(roleName, StringComparison.OrdinalIgnoreCase))
                   ?? throw new NotFoundException("Користувач не має цієї ролі");
        if (role.Name == RoleNames.User) throw new BadRequestException("Базову роль User не можна забрати");

        user.Roles.Remove(role);
        await users.SaveChangesAsync();
        return UserMapper.ToDto(user);
    }

    private async Task<User> GetUser(int id) =>
        await users.GetByIdAsync(id) ?? throw new NotFoundException($"Користувача з id {id} не знайдено");
}
