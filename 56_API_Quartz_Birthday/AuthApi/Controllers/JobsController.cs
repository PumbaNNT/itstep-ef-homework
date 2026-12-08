using AuthApi.Entities;
using AuthApi.Jobs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Quartz;

namespace AuthApi.Controllers;

// Для перевірки: адміністратор може запустити задачу привітань негайно, не чекаючи розкладу
[ApiController]
[Route("api/admin/jobs")]
[Authorize(Roles = RoleNames.Admin)]
public class JobsController(ISchedulerFactory schedulerFactory) : ControllerBase
{
    [HttpPost("birthday-greetings/run")]
    public async Task<IActionResult> RunBirthdayGreetings()
    {
        var scheduler = await schedulerFactory.GetScheduler();
        await scheduler.TriggerJob(BirthdayGreetingJob.Key);
        return Accepted(new { message = "Задачу запущено. Листи з'являться у папці emails (режим Pickup)" });
    }

    [HttpGet("birthday-greetings")]
    public async Task<object> Info()
    {
        var scheduler = await schedulerFactory.GetScheduler();
        var triggers = await scheduler.GetTriggersOfJob(BirthdayGreetingJob.Key);
        return triggers.Select(t => new
        {
            trigger = t.Key.Name,
            cron = (t as ICronTrigger)?.CronExpressionString,
            next = t.GetNextFireTimeUtc()?.ToLocalTime(),
            previous = t.GetPreviousFireTimeUtc()?.ToLocalTime()
        });
    }
}
