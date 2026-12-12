namespace AniGame.HtmlTemplating;

/// <summary>
/// Определяет контракт HTML-шаблонизатора для формирования
/// HTML-разметки на основе шаблона и модели данных.
/// </summary>
/// <remarks>
/// Поддерживает подстановку переменных, условия и циклы.
/// </remarks>
public interface IHtmlTemplateRenderer
{
    /// <summary>
    /// Выполняет обработку HTML-шаблона, переданного строкой.
    /// </summary>
    /// <param name="htmlTemplate">Исходный HTML-шаблон.</param>
    /// <param name="dataModel">Модель данных.</param>
    /// <returns>Сформированная HTML-строка.</returns>
    string RenderFromString(string htmlTemplate, object dataModel);

    /// <summary>
    /// Выполняет обработку HTML-шаблона из файла.
    /// </summary>
    /// <param name="filePath">Путь к HTML-шаблону.</param>
    /// <param name="dataModel">Модель данных.</param>
    /// <returns>Сформированная HTML-строка.</returns>
    string RenderFromFile(string filePath, object dataModel);

    /// <summary>
    /// Обрабатывает HTML-шаблон и сохраняет результат в файл.
    /// </summary>
    /// <param name="inputFilePath">Путь к исходному шаблону.</param>
    /// <param name="outputFilePath">Путь к выходному файлу.</param>
    /// <param name="dataModel">Модель данных.</param>
    /// <returns>Сформированная HTML-строка.</returns>
    string RenderToFile(
        string inputFilePath,
        string outputFilePath,
        object dataModel);
}