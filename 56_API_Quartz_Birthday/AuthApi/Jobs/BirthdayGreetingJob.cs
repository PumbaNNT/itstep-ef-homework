using System.Net;
using AuthApi.Data;
using AuthApi.Services;
using Microsoft.EntityFrameworkCore;
using Quartz;

namespace AuthApi.Jobs;

// Quartz-задача: щодня шукає підписаних користувачів, у яких сьогодні день народження,
// і надсилає їм лист-привітання. Розклад — appsettings.json -> Quartz:BirthdayCron.
[DisallowConcurrentExecution]
public class BirthdayGreetingJob(AppDbContext db, IEmailSender email, ILogger<BirthdayGreetingJob> logger) : IJob
{
    public static readonly JobKey Key = new("birthday-greetings");

    public async Task Execute(IJobExecutionContext context)
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.Now);
        int sent = await SendGreetingsAsync(today, context.CancellationToken);
        logger.LogInformation("BirthdayGreetingJob: {Date:dd.MM.yyyy}, надіслано привітань: {Count}", today, sent);
        context.Result = sent;
    }

    public async Task<int> SendGreetingsAsync(DateOnly today, CancellationToken token = default)
    {
        var candidates = await db.Users
            .Where(u => u.IsSubscribed && u.BirthDate != null &&
                        (u.LastBirthdayGreetingYear == null || u.LastBirthdayGreetingYear < today.Year))
            .ToListAsync(token);

        int sent = 0;
        foreach (var user in candidates.Where(u => IsBirthday(u.BirthDate!.Value, today)))
        {
            int age = today.Year - user.BirthDate!.Value.Year;
            await email.SendAsync(user.Email, "З днем народження! 🎉", $"""
                <div style="font-family:Arial,sans-serif;max-width:520px;margin:auto;padding:24px;text-align:center;border:1px solid #fde68a;border-radius:12px;background:#fffbeb">
                  <div style="font-size:48px">🎂</div>
                  <h2 style="color:#b45309">З днем народження, {WebUtility.HtmlEncode(user.UserName)}!</h2>
                  <p style="font-size:15px">Вітаємо з {age}-річчям! Бажаємо здоров'я, натхнення та успіхів у всьому.</p>
                  <p style="font-size:12px;color:#92400e">Ви отримали цей лист, бо підписані на розсилку. Відписатися можна у профілі.</p>
                </div>
                """);
            user.LastBirthdayGreetingYear = today.Year;
            sent++;
        }

        await db.SaveChangesAsync(token);
        return sent;
    }

    // народжені 29 лютого у невисокосний рік отримують привітання 28 лютого
    public static bool IsBirthday(DateOnly birthDate, DateOnly today)
    {
        if (birthDate.Month == today.Month && birthDate.Day == today.Day) return true;
        return birthDate is { Month: 2, Day: 29 } && today is { Month: 2, Day: 28 } && !DateTime.IsLeapYear(today.Year);
    }
}
