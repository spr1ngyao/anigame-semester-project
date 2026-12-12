using System.Net;
using System.Text;

namespace AniGame.Server;

public static class HttpResponseWriter
{
    public static async Task WriteAsync(
        HttpListenerContext context,
        byte[] buffer,
        int statusCode,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        var response = context.Response;

        response.StatusCode = statusCode;
        response.ContentType = contentType;
        response.ContentLength64 = buffer.Length;

        if (buffer.Length > 0 && context.Request.HttpMethod != "HEAD")
        {
            await response.OutputStream.WriteAsync(buffer, cancellationToken);
        }
    }

    public static async Task SendAsync(
        HttpListenerContext context,
        byte[] buffer,
        int statusCode,
        string contentType)
    {
        await WriteAsync(context, buffer, statusCode, contentType);

        context.Response.Close();
    }

    public static Task SendAsync(
        HttpListenerContext context,
        string content,
        int statusCode,
        string contentType = "text/plain; charset=utf-8")
    {
        byte[] buffer = Encoding.UTF8.GetBytes(content);

        return SendAsync(context, buffer, statusCode, contentType);
    }
}