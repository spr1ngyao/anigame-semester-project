using System.Net;

namespace AniGame.Server.Handlers;

public abstract class RequestHandler
{
    protected RequestHandler? Next { get; private set; }

    public void SetNext(RequestHandler next)
    {
        Next = next;
    }

    public abstract Task HandleAsync(HttpListenerContext context);

    protected Task HandleNextAsync(HttpListenerContext context)
    {
        if (Next != null)
        {
            return Next.HandleAsync(context);
        }

        return Task.CompletedTask;
    }
}