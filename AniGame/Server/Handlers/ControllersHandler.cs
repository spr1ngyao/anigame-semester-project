using System.Net;
using System.Reflection;
using AniGame.Server.Attributes;
using AniGame.Server.Authentication;
using AniGame.Server.Controllers;
using AniGame.Server.Results;
using AniGame.Server.Routing;

namespace AniGame.Server.Handlers;

public class ControllersHandler : RequestHandler
{
    private readonly Type[] _controllerTypes;
    private readonly Func<Type, BaseController> _controllerFactory;
    private readonly IUserSessionService _sessionService;

    public ControllersHandler(Func<Type, BaseController> controllerFactory, IUserSessionService sessionService)
    {
        _controllerFactory = controllerFactory;
        _sessionService = sessionService;

        _controllerTypes = Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(type =>
                type.IsClass &&
                !type.IsAbstract &&
                typeof(BaseController).IsAssignableFrom(type) &&
                type.GetCustomAttribute<ControllerAttribute>() != null)
            .ToArray();
    }

    public override async Task HandleAsync(HttpListenerContext context)
    {
        string path = context.Request.Url?.AbsolutePath ?? "/";

        // Поддержка коротких адресов
        path = path.TrimEnd('/').ToLowerInvariant() switch
        {
            "" or "/cards" or "/index.html" => "/cards/index",
            "/card" or "/card.html" => "/cards/details",
            _ => path
        };

        string[] segments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);

        if (segments.Length != 2)
        {
            await HandleNextAsync(context);
            return;
        }

        string controllerName = segments[0] + "Controller";
        string methodName = segments[1];

        // Поиск контроллера
        Type? controllerType = _controllerTypes.FirstOrDefault(type =>
            type.Name.Equals(controllerName, StringComparison.OrdinalIgnoreCase));

        if (controllerType == null)
        {
            await HandleNextAsync(context);
            return;
        }

        // Поиск методов контроллера
        MethodInfo[] methods = controllerType
            .GetMethods(
                BindingFlags.Public |
                BindingFlags.Instance |
                BindingFlags.DeclaredOnly)
            .Where(method =>
                method.Name.Equals(
                    methodName,
                    StringComparison.OrdinalIgnoreCase) &&
                (method.GetCustomAttribute<GetAttribute>() != null ||
                 method.GetCustomAttribute<PostAttribute>() != null))
            .ToArray();

        if (methods.Length == 0)
        {
            await HandleNextAsync(context);
            return;
        }

        string httpMethod = context.Request.HttpMethod;

        if (httpMethod == "HEAD")
        {
            httpMethod = "GET";
        }

        MethodInfo? action = methods.SingleOrDefault(method =>
            httpMethod switch
            {
                "GET" => method.GetCustomAttribute<GetAttribute>() != null,
                "POST" => method.GetCustomAttribute<PostAttribute>() != null,
                _ => false
            });

        if (action == null)
        {
            var allowedMethods = new List<string>();

            if (methods.Any(method => method.GetCustomAttribute<GetAttribute>() != null))
            {
                allowedMethods.Add("GET");
                allowedMethods.Add("HEAD");
            }

            if (methods.Any(method => method.GetCustomAttribute<PostAttribute>() != null))
            {
                allowedMethods.Add("POST");
            }

            context.Response.Headers["Allow"] = string.Join(", ", allowedMethods);

            await HttpResponseWriter.SendAsync(context, "405: Метод не поддерживается", 405);

            return;
        }

        // Проверка авторизации
        if (!IsAuthorized(context, controllerType, action))
        {
            await HttpResponseWriter.SendAsync(context, "401: Необходима авторизация", 401);
            
            return;
        }

        // Привязка параметров
        var (arguments, error) = await ModelBinder.BindAsync(context.Request, action);

        if (error != null)
        {
            await HttpResponseWriter.SendAsync(context, $"400: {error}", 400);

            return;
        }

        // Создание контроллера
        BaseController controller = _controllerFactory(controllerType);

        controller.InitializeContext(context, _sessionService);

        // Вызов метода
        object? actionResult = action.Invoke(controller, arguments);

        IHttpResult result = actionResult switch
        {
            IHttpResult httpResult => httpResult,
            Task<IHttpResult> task => await task,
            _ => throw new InvalidOperationException(
                "Некорректный результат метода контроллера.")
        };

        await result.ExecuteAsync(context);

        context.Response.Close();
    }

    private bool IsAuthorized(HttpListenerContext context, Type controllerType, MethodInfo method)
    {
        bool requiresAuthorization = controllerType.IsDefined(
                                         typeof(AuthorizeAttribute), true)
                                     || method.IsDefined(
                                         typeof(AuthorizeAttribute), true);

        if (!requiresAuthorization)
        {
            return true;
        }

        string? sessionId = context.Request.Cookies["sessionId"]?.Value;

        int? userId = _sessionService.GetUserId(sessionId);

        return userId.HasValue;
    }
}