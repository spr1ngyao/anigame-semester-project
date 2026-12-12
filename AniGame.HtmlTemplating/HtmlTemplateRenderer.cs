using System.Collections;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace AniGame.HtmlTemplating;

public class HtmlTemplateRenderer : IHtmlTemplateRenderer
{
    private const string NamePattern = @"[\p{L}_]\w*";
    private const string PathPattern = NamePattern + @"(?:\." + NamePattern + ")*";

    private const string TokenPattern =
        @"(\$\{[^}]*\}|\$\{|\$(?:if|foreach)\b(?:\s*\([^)]*\))?|\$(?:else|endif|endfor)\b)";

    public string RenderFromString(string htmlTemplate, object dataModel)
    {
        ArgumentNullException.ThrowIfNull(htmlTemplate);
        ArgumentNullException.ThrowIfNull(dataModel);

        string[] tokens = Regex.Split(htmlTemplate, TokenPattern);

        int position = 0;
        var variables = new Dictionary<string, object?>();

        string result = RenderBlock(
            tokens, ref position, dataModel, variables, true);

        if (position < tokens.Length)
            throw new InvalidOperationException(
                $"Неожиданная конструкция '{tokens[position]}'.");

        return result;
    }

    public string RenderFromFile(string filePath, object dataModel)
    {
        string template = File.ReadAllText(filePath);

        return RenderFromString(template, dataModel);
    }

    public string RenderToFile(
        string inputFilePath,
        string outputFilePath,
        object dataModel)
    {
        string result = RenderFromFile(inputFilePath, dataModel);

        File.WriteAllText(outputFilePath, result);

        return result;
    }

    private string RenderBlock(
        string[] tokens,
        ref int position,
        object dataModel,
        Dictionary<string, object?> variables,
        bool render)
    {
        var result = new StringBuilder();

        while (position < tokens.Length)
        {
            string token = tokens[position];

            // Обычный HTML-текст
            if (position % 2 == 0)
            {
                if (render)
                    result.Append(token);

                position++;
                continue;
            }

            // Конец текущего блока
            if (token is "$else" or "$endif" or "$endfor")
                break;

            position++;

            if (token.StartsWith("${"))
            {
                Match match = Regex.Match(
                    token, @"^\$\{(" + PathPattern + @")\}$");

                if (!match.Success)
                    throw new InvalidOperationException(
                        $"Некорректная переменная: {token}");

                if (render)
                {
                    object? value = GetPropertyValue(
                        dataModel, match.Groups[1].Value, variables);

                    result.Append(
                        WebUtility.HtmlEncode(value?.ToString() ?? ""));
                }
            }
            else if (token.StartsWith("$if"))
            {
                result.Append(RenderIf(
                    token, tokens, ref position,
                    dataModel, variables, render));
            }
            else if (token.StartsWith("$foreach"))
            {
                result.Append(RenderForeach(
                    token, tokens, ref position,
                    dataModel, variables, render));
            }
        }

        return result.ToString();
    }

    private string RenderIf(
        string token,
        string[] tokens,
        ref int position,
        object dataModel,
        Dictionary<string, object?> variables,
        bool render)
    {
        Match match = Regex.Match(
            token, @"^\$if\s*\(\s*(" + PathPattern + @")\s*\)$");

        if (!match.Success)
            throw new InvalidOperationException(
                $"Некорректное условие: {token}");

        bool condition = false;

        if (render)
        {
            object? value = GetPropertyValue(
                dataModel, match.Groups[1].Value, variables);

            if (value is not bool)
                throw new InvalidOperationException(
                    "Условие должно иметь тип bool.");

            condition = (bool)value;
        }

        string trueBlock = RenderBlock(
            tokens, ref position, dataModel,
            variables, render && condition);

        string falseBlock = "";

        if (position < tokens.Length && tokens[position] == "$else")
        {
            position++;

            falseBlock = RenderBlock(
                tokens, ref position, dataModel,
                variables, render && !condition);
        }

        ExpectToken(tokens, ref position, "$endif");

        return condition ? trueBlock : falseBlock;
    }

    private string RenderForeach(
        string token,
        string[] tokens,
        ref int position,
        object dataModel,
        Dictionary<string, object?> variables,
        bool render)
    {
        Match match = Regex.Match(
            token,
            @"^\$foreach\s*\(\s*var\s+(" + NamePattern +
            @")\s+in\s+(" + PathPattern + @")\s*\)$");

        if (!match.Success)
            throw new InvalidOperationException(
                $"Некорректный цикл: {token}");

        string variableName = match.Groups[1].Value;
        string collectionPath = match.Groups[2].Value;

        int bodyStart = position;

        // Находим конец цикла, не выполняя его содержимое
        RenderBlock(
            tokens, ref position, dataModel, variables, false);

        ExpectToken(tokens, ref position, "$endfor");

        if (!render)
            return "";

        object? value = GetPropertyValue(
            dataModel, collectionPath, variables);

        if (value == null)
            return "";

        if (value is not IEnumerable collection || value is string)
            throw new InvalidOperationException(
                $"'{collectionPath}' не является коллекцией.");

        var result = new StringBuilder();

        foreach (object? item in collection)
        {
            var localVariables =
                new Dictionary<string, object?>(variables);

            localVariables[variableName] = item;

            int bodyPosition = bodyStart;

            result.Append(RenderBlock(
                tokens, ref bodyPosition,
                dataModel, localVariables, true));
        }

        return result.ToString();
    }

    private object? GetPropertyValue(
        object dataModel,
        string propertyPath,
        Dictionary<string, object?> variables)
    {
        string[] properties = propertyPath.Split('.');

        object? currentValue = dataModel;
        int startIndex = 0;

        if (variables.TryGetValue(properties[0], out var localValue))
        {
            currentValue = localValue;
            startIndex = 1;
        }

        for (int i = startIndex; i < properties.Length; i++)
        {
            if (currentValue == null)
                return null;

            var property = currentValue.GetType()
                .GetProperty(properties[i]);

            if (property == null)
                throw new InvalidOperationException(
                    $"Свойство '{properties[i]}' не найдено.");

            currentValue = property.GetValue(currentValue);
        }

        return currentValue;
    }

    private void ExpectToken(
        string[] tokens,
        ref int position,
        string expectedToken)
    {
        if (position >= tokens.Length ||
            tokens[position] != expectedToken)
        {
            throw new InvalidOperationException(
                $"Ожидалась конструкция '{expectedToken}'.");
        }

        position++;
    }
}