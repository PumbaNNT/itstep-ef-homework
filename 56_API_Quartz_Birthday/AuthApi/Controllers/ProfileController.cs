using System.Security.Claims;
using AuthApi.Data;
using AuthApi.Dtos;
using AuthApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuthApi.Controllers;

// Профіль поточного користувача: дата народження і підписка на розсилку
[ApiController]
[Route("api/profile")]
[Authorize]
public class ProfileController(AppDbContext db) : ControllerBase
{
    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ProfileDto> Get() => ToDto(await CurrentUser());

    [HttpPut("birth-date")]
    public async Task<ProfileDto> SetBirthDate(BirthDateRequest request)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        if (request.BirthDate > today || request.BirthDate < today.AddYears(-120))
            throw new BadRequestException("Некоректна дата народження");

        var user = await CurrentUser();
        user.BirthDate = request.BirthDate;
        await db.SaveChangesAsync();
        return ToDto(user);
    }

    [HttpPost("subscribe")]
    public async Task<ProfileDto> Subscribe()
    {
        var user = await CurrentUser();
        user.IsSubscribed = true;
        await db.SaveChangesAsync();
        return ToDto(user);
    }

    [HttpPost("unsubscribe")]
    public async Task<ProfileDto> Unsubscribe()
    {
        var user = await CurrentUser();
        user.IsSubscribed = false;
        await db.SaveChangesAsync();
        return ToDto(user);
    }

    private async Task<Entities.User> CurrentUser() =>
        await db.Users.FirstOrDefaultAsync(u => u.Id == CurrentUserId) ?? throw new NotFoundException("Користувача не знайдено");

    private static ProfileDto ToDto(Entities.User u) => new(u.Id, u.Email, u.UserName, u.BirthDate, u.IsSubscribed);
}
