using System.Net;
using System.Text.RegularExpressions;
using AniGame.HtmlTemplating;
using AniGame.Server.Attributes;
using AniGame.Server.Controllers;
using AniGame.Server.Results;

namespace AniGame.Controllers;

[Controller]
public class AuthController : BaseController
{
    private readonly IHtmlTemplateRenderer _renderer;

    public AuthController(IHtmlTemplateRenderer renderer)
    {
        _renderer = renderer;
    }

    [Get]
    public IHttpResult Login()
    {
        string? sessionId =
            Context.Request.Cookies["sessionId"]?.Value;

        if (SessionService.GetUserId(sessionId).HasValue)
        {
            return Redirect("/admin/index");
        }

        return LoginView();
    }

    [Post]
    public IHttpResult Login(
        string? login = null,
        string? password = null)
    {
        if (!IsSameOrigin())
        {
            return Html("<h1>403: Forbidden</h1>", 403);
        }

        if (!string.IsNullOrEmpty(Context.Request.Url?.Query))
        {
            return Html("<h1>400: Bad Request</h1>", 400);
        }

        // Валидация формы
        if (string.IsNullOrWhiteSpace(login) ||
            !Regex.IsMatch(login, @"\A[a-zA-Z0-9_]{3,30}\z"))
        {
            return LoginView("Invalid login format.", 400);
        }

        if (string.IsNullOrWhiteSpace(password) ||
            password.Length > 128)
        {
            return LoginView("Invalid password format.", 400);
        }

        // Учётные данные администратора
        const string adminLogin = "admin";
        const string adminPassword = "password";

        // Проверка учётных данных
        if (login != adminLogin || password != adminPassword)
        {
            return LoginView("Invalid login or password.", 401);
        }

        // Удаление предыдущего сеанса
        string? oldSessionId =
            Context.Request.Cookies["sessionId"]?.Value;

        SessionService.RemoveSession(oldSessionId);

        // Создание нового сеанса
        string sessionId = SessionService.CreateSession(1);

        var cookie = new Cookie(
            "sessionId",
            sessionId,
            "/")
        {
            HttpOnly = true,
            Secure = Context.Request.IsSecureConnection,
            Expires = DateTime.UtcNow.AddMinutes(30)
        };

        Context.Response.SetCookie(cookie);

        return Redirect("/admin/index");
    }

    [Post]
    [Authorize]
    public IHttpResult Logout()
    {
        if (!IsSameOrigin())
        {
            return Html("<h1>403: Forbidden</h1>", 403);
        }

        string? sessionId =
            Context.Request.Cookies["sessionId"]?.Value;

        SessionService.RemoveSession(sessionId);

        var cookie = new Cookie(
            "sessionId",
            string.Empty,
            "/")
        {
            HttpOnly = true,
            Secure = Context.Request.IsSecureConnection,
            Expires = DateTime.UtcNow.AddDays(-1)
        };

        Context.Response.SetCookie(cookie);

        return Redirect("/auth/login");
    }

    private IHttpResult LoginView(
        string? error = null,
        int statusCode = 200)
    {
        string filePath = Path.Combine(
            AppContext.BaseDirectory,
            "Views",
            "Auth",
            "Login.html");

        var model = new
        {
            HasError = !string.IsNullOrEmpty(error),
            Error = error ?? ""
        };

        string html = _renderer.RenderFromFile(filePath, model);

        Context.Response.Headers["Cache-Control"] = "no-store";

        return Html(html, statusCode);
    }
}