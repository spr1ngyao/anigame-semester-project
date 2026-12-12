using System.Net;
using System.Text.Json;

namespace AniGame.Server.Results;

public sealed class JsonResult : IHttpResult
{
    private readonly object _data;
    private readonly int _statusCode;

    public JsonResult(object data, int statusCode = 200)
    {
        _data = data;
        _statusCode = statusCode;
    }

    public async Task ExecuteAsync(HttpListenerContext context, CancellationToken cancellationToken = default)
    {
        byte[] buffer = JsonSerializer.SerializeToUtf8Bytes(_data);

        await HttpResponseWriter.WriteAsync(
            context,
            buffer,
            _statusCode,
            "application/json; charset=utf-8",
            cancellationToken);
    }
}