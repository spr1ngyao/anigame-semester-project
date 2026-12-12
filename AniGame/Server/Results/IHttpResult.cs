using System.Net;

namespace AniGame.Server.Results;

public interface IHttpResult
{
    Task ExecuteAsync(HttpListenerContext context, CancellationToken cancellationToken = default);
}