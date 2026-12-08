using System.Net;
using System.Security.Claims;
using AuthApi.Dtos;
using AuthApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthApi.Controllers;

[ApiController]
public class AccountController(IAccountService account) : ControllerBase
{
    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // 1. Зміна пароля
    [Authorize]
    [HttpPost("api/account/change-password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest request)
    {
        await account.ChangePasswordAsync(CurrentUserId, request);
        return Ok(new { message = "Пароль змінено" });
    }

    // 2. Забули пароль -> лист з посиланням
    [HttpPost("api/account/forgot-password")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordRequest request)
    {
        await account.ForgotPasswordAsync(request.Email);
        return Ok(new { message = "Якщо такий email зареєстровано, на нього надіслано лист з інструкціями" });
    }

    // 2. Новий пароль за токеном
    [HttpPost("api/account/reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordRequest request)
    {
        await account.ResetPasswordAsync(request);
        return Ok(new { message = "Пароль змінено. Тепер можна увійти з новим паролем" });
    }

    // 2. Сторінка, на яку веде кнопка з листа: форма введення нового пароля
    [HttpGet("account/reset-password")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public ContentResult ResetPasswordPage([FromQuery] string token) =>
        Html("Новий пароль", $$"""
            <form id="f">
              <input type="hidden" id="token" value="{{WebUtility.HtmlEncode(token)}}">
              <label>Новий пароль<input type="password" id="p1" minlength="6" required></label>
              <label>Повторіть пароль<input type="password" id="p2" minlength="6" required></label>
              <button>Змінити пароль</button>
              <p id="msg"></p>
            </form>
            <script>
              document.getElementById('f').addEventListener('submit', async e => {
                e.preventDefault();
                const msg = document.getElementById('msg');
                const p1 = document.getElementById('p1').value, p2 = document.getElementById('p2').value;
                if (p1 !== p2) { msg.textContent = 'Паролі не збігаються'; return; }
                const res = await fetch('/api/account/reset-password', {
                  method: 'POST', headers: { 'Content-Type': 'application/json' },
                  body: JSON.stringify({ token: document.getElementById('token').value, newPassword: p1 })
                });
                const data = await res.json();
                msg.textContent = data.message || data.error || 'Помилка: перевірте пароль (мінімум 6 символів)';
                if (res.ok) e.target.querySelector('button').disabled = true;
              });
            </script>
            """);

    // 3. Запит на зміну email -> лист на нову пошту
    [Authorize]
    [HttpPost("api/account/change-email")]
    public async Task<IActionResult> ChangeEmail(ChangeEmailRequest request)
    {
        await account.RequestEmailChangeAsync(CurrentUserId, request);
        return Ok(new { message = "На нову пошту надіслано лист для підтвердження. Email зміниться після підтвердження" });
    }

    // 3. Посилання з листа: підтвердження нової пошти
    [HttpGet("api/account/confirm-email-change")]
    public async Task<ContentResult> ConfirmEmailChange([FromQuery] string token)
    {
        try
        {
            string email = await account.ConfirmEmailChangeAsync(token);
            return Html("Email підтверджено", $"<p>Готово! Ваш новий email: <b>{WebUtility.HtmlEncode(email)}</b>.</p><p>Увійдіть знову, щоб отримати новий токен.</p>");
        }
        catch (AppException ex)
        {
            var page = Html("Помилка", $"<p>{WebUtility.HtmlEncode(ex.Message)}</p>");
            page.StatusCode = ex.StatusCode;
            return page;
        }
    }

    private static ContentResult Html(string title, string body) => new()
    {
        ContentType = "text/html; charset=utf-8",
        Content = $$"""
            <!DOCTYPE html><html lang="uk"><head><meta charset="utf-8"><title>{{title}}</title>
            <style>
              body{font-family:Arial,sans-serif;background:#f3f4f6;display:flex;justify-content:center;padding-top:60px}
              main{background:#fff;padding:28px 32px;border-radius:12px;box-shadow:0 4px 16px rgba(0,0,0,.08);width:360px}
              label{display:block;margin:12px 0;font-size:14px} input{display:block;width:100%;padding:9px;margin-top:4px;box-sizing:border-box}
              button{background:#2563eb;color:#fff;border:0;padding:10px 18px;border-radius:8px;cursor:pointer}
            </style></head>
            <body><main><h2>{{title}}</h2>{{body}}</main></body></html>
            """
    };
}
