using AniGame.Controllers;
using AniGame.HtmlTemplating;
using AniGame.ORM;
using AniGame.Repositories;
using AniGame.Services;
using AniGame.Services.Authentication;
using AniGame.Server;
using AniGame.Server.Authentication;
using AniGame.Server.Configuration;
using AniGame.Server.Controllers;
using AniGame.Server.Handlers;
using Npgsql;

namespace AniGame;

class Program
{
    static async Task Main(string[] args)
    {
        try
        {
            // Загрузка настроек сервера
            var (prefix, rootPath) =
                await ConfigurationManager.LoadAsync();

            // Настройки базы данных
            var connectionString = new NpgsqlConnectionStringBuilder
            {
                Host = Environment.GetEnvironmentVariable("ANIGAME_DB_HOST")
                       ?? "localhost",
                Port = 5432,
                Database = "anigame",
                Username = "postgres",
                Password = Environment.GetEnvironmentVariable("ANIGAME_DB_PASSWORD")
                    ?? throw new InvalidOperationException("Не задан пароль PostgreSQL.")
            };

            // ORM
            IOrmContext orm =
                new OrmContext(connectionString.ConnectionString);

            // Репозитории
            var cardRepository = new CardRepository(orm);
            var seriesRepository = new SeriesRepository(orm);
            var elementRepository = new ElementRepository(orm);
            var talentRepository = new TalentRepository(orm);

            // Сервис карточек
            var cardService = new CardService(
                cardRepository,
                seriesRepository,
                elementRepository,
                talentRepository);
            
            var adminService = new AdminService(
                cardRepository,
                seriesRepository,
                elementRepository,
                talentRepository);

            // Сервис пользовательских сеансов
            IUserSessionService sessionService = new UserSessionService();

            // Шаблонизатор
            IHtmlTemplateRenderer renderer = new HtmlTemplateRenderer();

            // Фабрика контроллеров
            BaseController CreateController(Type type)
            {
                if (type == typeof(CardsController))
                {
                    return new CardsController(cardService, renderer);
                }

                if (type == typeof(AuthController))
                {
                    return new AuthController(renderer);
                }

                if (type == typeof(AdminController))
                {
                    return new AdminController(adminService, renderer);
                }

                return (BaseController)Activator.CreateInstance(type)!;
            }

            // Обработчики запросов
            var staticFilesHandler = new StaticFilesHandler(rootPath);

            var controllersHandler = new ControllersHandler(CreateController, sessionService);

            var notFoundHandler = new NotFoundHandler();

            // Цепочка обработчиков
            staticFilesHandler.SetNext(controllersHandler);
            controllersHandler.SetNext(notFoundHandler);

            // Запуск сервера
            HttpServer server = new HttpServer(staticFilesHandler);

            await server.RunAsync(prefix);
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                $"Ошибка запуска сервера: {ex.Message}");
        }
    }
}