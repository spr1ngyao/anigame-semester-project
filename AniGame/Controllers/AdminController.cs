using AniGame.HtmlTemplating;
using AniGame.Models;
using AniGame.Services;
using AniGame.Server.Attributes;
using AniGame.Server.Controllers;
using AniGame.Server.Results;

namespace AniGame.Controllers;

[Controller]
[Authorize]
public class AdminController : BaseController
{
    private readonly AdminService _adminService;
    private readonly IHtmlTemplateRenderer _renderer;

    public AdminController(
        AdminService adminService,
        IHtmlTemplateRenderer renderer)
    {
        _adminService = adminService;
        _renderer = renderer;
    }

    [Get]
    public async Task<IHttpResult> Index()
    {
        var model = await _adminService.GetCatalogAsync();

        return View("Index.html", model);
    }

    [Get]
    public async Task<IHttpResult> Create()
    {
        var model = await _adminService.GetFormAsync(
            new Card(),
            "Add card",
            "/admin/create");

        return View("CardForm.html", model);
    }

    [Post]
    public async Task<IHttpResult> Create(
        int? originalId = null,
        string? name = null,
        int? seriesId = null,
        int? elementId = null,
        int? talentId = null,
        string? imageUrl = null,
        int? hp = null,
        int? atk = null,
        int? def = null,
        int? spd = null,
        string? talentDescription = null,
        string? quote = null,
        string? artist = null,
        bool isLatestPatch = false)
    {
        if (!IsSameOrigin())
        {
            return Html("<h1>403: Forbidden</h1>", 403);
        }

        if (!string.IsNullOrEmpty(Context.Request.Url?.Query))
        {
            return Html("<h1>400: Bad Request</h1>", 400);
        }

        var card = new Card
        {
            OriginalId = originalId ?? 0,
            Name = name?.Trim() ?? "",
            SeriesId = seriesId ?? 0,
            ElementId = elementId ?? 0,
            TalentId = talentId ?? 0,
            ImageUrl = imageUrl?.Trim() ?? "",
            Hp = hp ?? 0,
            Atk = atk ?? 0,
            Def = def ?? 0,
            Spd = spd ?? 0,
            TalentDescription = talentDescription?.Trim() ?? "",
            Quote = string.IsNullOrWhiteSpace(quote)
                ? null : quote.Trim(),
            Artist = string.IsNullOrWhiteSpace(artist)
                ? null : artist.Trim(),
            IsLatestPatch = isLatestPatch
        };

        string? error = await _adminService.CreateAsync(card);

        if (error != null)
        {
            var model = await _adminService.GetFormAsync(
                card,
                "Add card",
                "/admin/create",
                error);

            return View("CardForm.html", model, 400);
        }

        return Redirect("/admin/index");
    }

    [Get]
    public async Task<IHttpResult> Edit(int id)
    {
        if (id <= 0)
        {
            return Html("<h1>400: Bad Request</h1>", 400);
        }

        var card = await _adminService.GetByIdAsync(id);

        if (card == null)
        {
            return Html("<h1>404: Card not found</h1>", 404);
        }

        var model = await _adminService.GetFormAsync(
            card,
            "Edit card",
            "/admin/edit");

        return View("CardForm.html", model);
    }

    [Post]
    public async Task<IHttpResult> Edit(
        int id,
        int? originalId = null,
        string? name = null,
        int? seriesId = null,
        int? elementId = null,
        int? talentId = null,
        string? imageUrl = null,
        int? hp = null,
        int? atk = null,
        int? def = null,
        int? spd = null,
        string? talentDescription = null,
        string? quote = null,
        string? artist = null,
        bool isLatestPatch = false)
    {
        if (!IsSameOrigin())
        {
            return Html("<h1>403: Forbidden</h1>", 403);
        }

        if (id <= 0 ||
            !string.IsNullOrEmpty(Context.Request.Url?.Query))
        {
            return Html("<h1>400: Bad Request</h1>", 400);
        }

        var card = new Card
        {
            Id = id,
            OriginalId = originalId ?? 0,
            Name = name?.Trim() ?? "",
            SeriesId = seriesId ?? 0,
            ElementId = elementId ?? 0,
            TalentId = talentId ?? 0,
            ImageUrl = imageUrl?.Trim() ?? "",
            Hp = hp ?? 0,
            Atk = atk ?? 0,
            Def = def ?? 0,
            Spd = spd ?? 0,
            TalentDescription = talentDescription?.Trim() ?? "",
            Quote = string.IsNullOrWhiteSpace(quote)
                ? null : quote.Trim(),
            Artist = string.IsNullOrWhiteSpace(artist)
                ? null : artist.Trim(),
            IsLatestPatch = isLatestPatch
        };

        string? error = await _adminService.UpdateAsync(card);

        if (error != null)
        {
            var model = await _adminService.GetFormAsync(
                card,
                "Edit card",
                "/admin/edit",
                error);

            return View("CardForm.html", model, 400);
        }

        return Redirect("/admin/index");
    }
    
    [Get]
    public async Task<IHttpResult> ConfirmDelete(int id)
    {
        if (id <= 0)
        {
            return Html("<h1>400: Bad Request</h1>", 400);
        }

        var card = await _adminService.GetByIdAsync(id);

        if (card == null)
        {
            return Html("<h1>404: Card not found</h1>", 404);
        }

        return View("Delete.html", card);
    }

    [Post]
    public async Task<IHttpResult> Delete(int id)
    {
        if (!IsSameOrigin())
        {
            return Html("<h1>403: Forbidden</h1>", 403);
        }

        if (id <= 0 ||
            !string.IsNullOrEmpty(Context.Request.Url?.Query))
        {
            return Html("<h1>400: Bad Request</h1>", 400);
        }

        int affectedRows = await _adminService.DeleteAsync(id);

        if (affectedRows == 0)
        {
            return Html("<h1>404: Card not found</h1>", 404);
        }

        return Redirect("/admin/index");
    }

    private IHttpResult View(
        string fileName,
        object model,
        int statusCode = 200)
    {
        string filePath = Path.Combine(
            AppContext.BaseDirectory,
            "Views",
            "Admin",
            fileName);

        string html = _renderer.RenderFromFile(filePath, model);

        Context.Response.Headers["Cache-Control"] = "no-store";

        return Html(html, statusCode);
    }
}