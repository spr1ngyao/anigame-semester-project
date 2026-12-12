using System.Net;

namespace AniGame.Server.Handlers;

public class NotFoundHandler : RequestHandler
{
    public override async Task HandleAsync(HttpListenerContext context)
    {
        await HttpResponseWriter.SendAsync(context, "404: Страница не найдена", 404);
    }
}