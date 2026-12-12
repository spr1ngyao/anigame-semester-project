using System.Text.Json;

namespace AniGame.Server.Configuration;

public static class ConfigurationManager
{
    public static async Task<(string Prefix, string RootPath)> LoadAsync()
    {
        string settingsPath = Path.Combine(
            AppContext.BaseDirectory, "settings.json");

        string json = await File.ReadAllTextAsync(settingsPath);

        ServerSettings settings =
            JsonSerializer.Deserialize<ServerSettings>(json)
            ?? throw new InvalidDataException("Настройки сервера отсутствуют.");

        // Проверка настроек
        if (string.IsNullOrWhiteSpace(settings.Address) ||
            Uri.CheckHostName(settings.Address) == UriHostNameType.Unknown)
        {
            throw new InvalidDataException("Неверный адрес сервера.");
        }

        if (settings.Port < 1 || settings.Port > 65535)
        {
            throw new InvalidDataException("Неверный порт сервера.");
        }

        if (string.IsNullOrWhiteSpace(settings.StaticDirectory))
        {
            throw new InvalidDataException("Не указана директория.");
        }

        // Формирование пути к публичной директории
        string rootPath = Path.TrimEndingDirectorySeparator(
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, settings.StaticDirectory)));

        if (!Directory.Exists(rootPath))
        {
            throw new DirectoryNotFoundException("Директория не найдена.");
        }

        // Формирование адреса прослушивания
        string prefix =
            Environment.GetEnvironmentVariable("ANIGAME_HTTP_PREFIX")
            ?? new UriBuilder("http", settings.Address, settings.Port, "/").Uri.AbsoluteUri;

        return (prefix, rootPath);
    }
}