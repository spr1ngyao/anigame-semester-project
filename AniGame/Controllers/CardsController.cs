using AniGame.HtmlTemplating;
using AniGame.Services;
using AniGame.Server.Attributes;
using AniGame.Server.Controllers;
using AniGame.Server.Results;

namespace AniGame.Controllers;

[Controller]
public class CardsController : BaseController
{
    private readonly CardService _cardService;
    private readonly IHtmlTemplateRenderer _renderer;

    public CardsController(CardService cardService, IHtmlTemplateRenderer renderer)
    {
        _cardService = cardService;
        _renderer = renderer;
    }

    [Get]
    public async Task<IHttpResult> Index(
        string? search = null,
        string? series = null,
        string? element = null,
        string sort = "newest",
        bool latestOnly = false)
    {
        var model = await _cardService.GetCatalogAsync(search, series, element, sort, latestOnly);

        return View("Index.html", model);
    }

    [Get]
    public async Task<IHttpResult> Details(int id)
    {
        var model = await _cardService.GetDetailsAsync(id);

        if (model == null)
        {
            return Html("<h1>404: Card not found</h1>", 404);
        }

        return View("Details.html", model);
    }

    private IHttpResult View(string fileName, object model)
    {
        string filePath = Path.Combine(AppContext.BaseDirectory, "Views", "Cards", fileName);

        string html = _renderer.RenderFromFile(filePath, model);

        return Html(html);
    }
}