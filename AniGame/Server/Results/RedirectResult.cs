using System.Net;

namespace AniGame.Server.Results;

public sealed class RedirectResult : IHttpResult
{
    private readonly string _location;

    public RedirectResult(string location)
    {
        _location = location;
    }

    public Task ExecuteAsync(HttpListenerContext context, CancellationToken cancellationToken = default)
    {
        context.Response.StatusCode = 303;
        context.Response.RedirectLocation = _location;
        context.Response.ContentLength64 = 0;

        return Task.CompletedTask;
    }
}