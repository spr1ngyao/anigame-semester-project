using System.Net;
using AniGame.Server.Handlers;

namespace AniGame.Server;

public class HttpServer
{
    private readonly RequestHandler _firstHandler;

    public HttpServer(RequestHandler firstHandler)
    {
        _firstHandler = firstHandler;
    }

    public async Task RunAsync(string prefix)
    {
        using HttpListener server = new HttpListener();

        server.Prefixes.Add(prefix);
        server.Start();

        Console.WriteLine($"Сервер запущен: {prefix}");
        Console.WriteLine("Ожидание подключений...");

        using SemaphoreSlim semaphore = new SemaphoreSlim(16, 16);

        while (server.IsListening)
        {
            await semaphore.WaitAsync();

            HttpListenerContext context;

            try
            {
                context = await server.GetContextAsync();
            }
            catch (Exception ex)
            {
                semaphore.Release();

                Console.WriteLine($"Ошибка получения запроса: {ex.Message}");

                if (!server.IsListening || ex is not HttpListenerException)
                {
                    break;
                }

                await Task.Delay(100);
                continue;
            }

            _ = ProcessRequestAsync(context, semaphore);
        }

        // Дожидаемся завершения запущенных обработчиков
        for (int i = 0; i < 16; i++)
        {
            await semaphore.WaitAsync();
        }
    }

    private async Task ProcessRequestAsync(HttpListenerContext context, SemaphoreSlim semaphore)
    {
        try
        {
            Console.WriteLine($"{context.Request.HttpMethod} " + $"{context.Request.Url?.AbsolutePath}");

            await _firstHandler.HandleAsync(context);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);

            try
            {
                context.Response.RedirectLocation = null;
                context.Response.Headers.Remove("Allow");

                await HttpResponseWriter.SendAsync(context, "500: Внутренняя ошибка сервера", 500);
            }
            catch (Exception responseEx)
            {
                Console.WriteLine(responseEx);

                try
                {
                    context.Response.Abort();
                }
                catch (Exception closeEx)
                {
                    Console.WriteLine(closeEx);
                }
            }
        }
        finally
        {
            semaphore.Release();
        }
    }
}