using System.Net;
using AniGame.Server.Authentication;
using AniGame.Server.Results;

namespace AniGame.Server.Controllers;

public abstract class BaseController
{
    protected HttpListenerContext Context { get; private set; } = null!;

    protected IUserSessionService SessionService
    {
        get;
        private set;
    } = null!;

    internal void InitializeContext(HttpListenerContext context, IUserSessionService sessionService)
    {
        Context = context;
        SessionService = sessionService;
    }

    protected IHttpResult Html(string html, int statusCode = 200)
    {
        return new HtmlResult(html, statusCode);
    }

    protected IHttpResult Json(object data, int statusCode = 200)
    {
        return new JsonResult(data, statusCode);
    }

    protected IHttpResult Redirect(string location)
    {
        return new RedirectResult(location);
    }

    protected bool IsSameOrigin()
    {
        string? origin = Context.Request.Headers["Origin"];

        string? expectedOrigin = Context.Request.Url?.GetLeftPart(UriPartial.Authority);

        return origin != null && string.Equals(origin, expectedOrigin, StringComparison.OrdinalIgnoreCase);
    }
}