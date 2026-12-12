using System.Globalization;
using System.Net;
using System.Reflection;
using System.Text;

namespace AniGame.Server.Routing;

public static class ModelBinder
{
    public static async Task<(object?[] Arguments, string? Error)> BindAsync(
        HttpListenerRequest request,
        MethodInfo method)
    {
        ParameterInfo[] parameters = method.GetParameters();
        object?[] arguments = new object?[parameters.Length];

        if (parameters.Length == 0)
        {
            return (arguments, null);
        }

        Dictionary<string, string> formData = new(StringComparer.OrdinalIgnoreCase);

        // Получение данных POST-формы
        if (request.HttpMethod == "POST" && request.HasEntityBody)
        {
            string contentType = (request.ContentType ?? "").Split(';', 2)[0].Trim();

            if (!contentType.Equals("application/x-www-form-urlencoded", StringComparison.OrdinalIgnoreCase))
            {
                return (arguments, "Неподдерживаемый формат тела запроса.");
            }

            using var reader = new StreamReader(request.InputStream, request.ContentEncoding, leaveOpen: true);

            var body = new StringBuilder();
            char[] buffer = new char[4096];
            int count;

            while ((count = await reader.ReadAsync(buffer.AsMemory())) > 0)
            {
                body.Append(buffer, 0, count);

                if (body.Length > 65536)
                {
                    return (arguments, "Слишком большое тело запроса.");
                }
            }

            formData = ParseFormData(body.ToString());
        }

        var nullabilityContext = new NullabilityInfoContext();

        // Привязка параметров метода
        for (int i = 0; i < parameters.Length; i++)
        {
            ParameterInfo parameter = parameters[i];
            string name = parameter.Name!;

            Type parameterType = parameter.ParameterType;
            Type? nullableType = Nullable.GetUnderlyingType(parameterType);

            // Сначала ищем значение в Body, затем в Query
            if (!formData.TryGetValue(name, out string? value))
            {
                value = request.QueryString.GetValues(name)?.LastOrDefault();
            }

            // Обработка отсутствующего параметра
            if (value == null)
            {
                if (parameter.HasDefaultValue)
                {
                    arguments[i] = parameter.DefaultValue;
                    continue;
                }

                bool allowsNull = nullableType != null ||
                    (!parameterType.IsValueType &&
                     nullabilityContext.Create(parameter).ReadState ==
                     NullabilityState.Nullable);

                if (allowsNull)
                {
                    arguments[i] = null;
                    continue;
                }

                return (arguments, $"Отсутствует обязательный параметр: {name}");
            }

            // Пустое значение для Nullable-типа
            if (value.Length == 0 && nullableType != null)
            {
                arguments[i] = null;
                continue;
            }

            Type targetType = nullableType ?? parameterType;

            // Преобразование значения в нужный тип
            try
            {
                arguments[i] = ConvertValue(value, targetType);
            }
            catch (Exception ex) when (
                ex is FormatException or
                OverflowException or
                InvalidCastException or
                ArgumentException)
            {
                return (arguments, $"Некорректное значение параметра: {name}");
            }
        }

        return (arguments, null);
    }

    private static Dictionary<string, string> ParseFormData(string body)
    {
        Dictionary<string, string> result = new(StringComparer.OrdinalIgnoreCase);

        foreach (string pair in body.Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            string[] parts = pair.Split('=', 2);

            string key = WebUtility.UrlDecode(parts[0]);
            string value = parts.Length == 2
                ? WebUtility.UrlDecode(parts[1])
                : "";

            result[key] = value;
        }

        return result;
    }

    private static object ConvertValue(string value, Type targetType)
    {
        if (targetType == typeof(string))
        {
            return value;
        }

        if (targetType == typeof(Guid))
        {
            return Guid.Parse(value);
        }

        if (targetType.IsEnum)
        {
            return Enum.Parse(targetType, value, ignoreCase: true);
        }

        return Convert.ChangeType(value, targetType, CultureInfo.InvariantCulture);
    }
}