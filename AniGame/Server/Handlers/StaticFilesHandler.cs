using System.Net;

namespace AniGame.Server.Handlers;

public class StaticFilesHandler : RequestHandler
{
    private readonly string _rootPath;

    public StaticFilesHandler(string rootPath)
    {
        _rootPath = rootPath;
    }

    public override async Task HandleAsync(
        HttpListenerContext context)
    {
        var request = context.Request;

        if (request.HttpMethod != "GET" &&
            request.HttpMethod != "HEAD")
        {
            await HandleNextAsync(context);
            return;
        }

        string? path = request.Url?.AbsolutePath;

        // Поиск index.html при запросе каталога
        if (path != null && path.EndsWith('/'))
        {
            path += "index.html";
        }

        string? filePath = StaticFiles.GetFilePath(
            _rootPath, path);

        if (filePath != null && Directory.Exists(filePath))
        {
            filePath = Path.Combine(filePath, "index.html");
        }

        if (filePath != null && File.Exists(filePath))
        {
            string contentType = StaticFiles.GetContentType(filePath);

            if (contentType != "application/octet-stream")
            {
                byte[] buffer = await File.ReadAllBytesAsync(filePath);

                await HttpResponseWriter.SendAsync(
                    context, buffer, 200, contentType);

                return;
            }
        }

        await HandleNextAsync(context);
    }
}