using System.Net;
using System.Text;

namespace AniGame.Server.Results;

public sealed class HtmlResult : IHttpResult
{
    private readonly string _html;
    private readonly int _statusCode;

    public HtmlResult(string html, int statusCode = 200)
    {
        _html = html;
        _statusCode = statusCode;
    }

    public async Task ExecuteAsync(HttpListenerContext context, CancellationToken cancellationToken = default)
    {
        byte[] buffer = Encoding.UTF8.GetBytes(_html);

        await HttpResponseWriter.WriteAsync(
            context,
            buffer,
            _statusCode,
            "text/html; charset=utf-8",
            cancellationToken);
    }
}