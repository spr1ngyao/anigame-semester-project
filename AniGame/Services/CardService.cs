using AniGame.Repositories;
using AniGame.ViewModels;

namespace AniGame.Services;

public class CardService
{
    private readonly CardRepository _cardRepository;
    private readonly SeriesRepository _seriesRepository;
    private readonly ElementRepository _elementRepository;
    private readonly TalentRepository _talentRepository;

    public CardService(
        CardRepository cardRepository,
        SeriesRepository seriesRepository,
        ElementRepository elementRepository,
        TalentRepository talentRepository)
    {
        _cardRepository = cardRepository;
        _seriesRepository = seriesRepository;
        _elementRepository = elementRepository;
        _talentRepository = talentRepository;
    }

    public async Task<CatalogViewModel> GetCatalogAsync(
        string? search = null,
        string? series = null,
        string? element = null,
        string sort = "newest",
        bool latestOnly = false)
    {
        // Загрузка данных из базы
        var cards = await _cardRepository.GetAllAsync();
        var seriesList = await _seriesRepository.GetAllAsync();
        var elements = await _elementRepository.GetAllAsync();
        var talents = await _talentRepository.GetAllAsync();

        // Словари для получения связанных сущностей по ID
        var seriesById = seriesList.ToDictionary(s => s.Id);
        var elementsById = elements.ToDictionary(e => e.Id);
        var talentsById = talents.ToDictionary(t => t.Id);

        // Объединение данных
        IEnumerable<CardViewModel> result = cards.Select(card =>
            new CardViewModel(
                card,
                seriesById[card.SeriesId],
                elementsById[card.ElementId],
                talentsById[card.TalentId]));

        search = search?.Trim() ?? "";
        series = series?.Trim() ?? "";
        element = element?.Trim() ?? "";

        // Поиск
        if (!string.IsNullOrWhiteSpace(search))
        {
            result = result.Where(item =>
                item.Card.Name.Contains(
                    search, StringComparison.OrdinalIgnoreCase) ||
                item.Series.Name.Contains(
                    search, StringComparison.OrdinalIgnoreCase) ||
                item.Card.OriginalId.ToString().Contains(search));
        }

        // Фильтрация по серии
        if (!string.IsNullOrWhiteSpace(series))
        {
            result = result.Where(item =>
                item.Series.Name.Contains(
                    series, StringComparison.OrdinalIgnoreCase));
        }

        // Фильтрация по стихии
        if (!string.IsNullOrWhiteSpace(element) &&
            !element.Equals(
                "all-elements",
                StringComparison.OrdinalIgnoreCase))
        {
            result = result.Where(item =>
                item.Element.Name.Equals(
                    element, StringComparison.OrdinalIgnoreCase));
        }

        // Фильтрация по последнему обновлению
        if (latestOnly)
        {
            result = result.Where(item =>
                item.Card.IsLatestPatch);
        }

        // Сортировка
        result = sort switch
        {
            "oldest" => result.OrderBy(
                item => item.Card.OriginalId),

            "a-z" => result.OrderBy(
                item => item.Card.Name,
                StringComparer.OrdinalIgnoreCase),

            "z-a" => result.OrderByDescending(
                item => item.Card.Name,
                StringComparer.OrdinalIgnoreCase),

            "health-points" => result.OrderByDescending(
                item => item.Card.Hp),

            "attack" => result.OrderByDescending(
                item => item.Card.Atk),

            "speed" => result.OrderByDescending(
                item => item.Card.Spd),

            "deffence" => result.OrderByDescending(
                item => item.Card.Def),

            _ => result.OrderByDescending(
                item => item.Card.OriginalId)
        };

        return new CatalogViewModel(
            result.ToList(),
            seriesList.OrderBy(s => s.Name).ToList(),
            elements.OrderBy(e => e.Name).ToList(),
            search,
            series,
            element,
            sort,
            latestOnly);
    }

    public async Task<CardViewModel?> GetDetailsAsync(int id)
    {
        if (id <= 0)
        {
            return null;
        }

        var card = await _cardRepository.GetByIdAsync(id);

        if (card == null)
        {
            return null;
        }

        var series = await _seriesRepository
            .GetByIdAsync(card.SeriesId);

        var element = await _elementRepository
            .GetByIdAsync(card.ElementId);

        var talent = await _talentRepository
            .GetByIdAsync(card.TalentId);

        if (series == null || element == null || talent == null)
        {
            throw new InvalidOperationException(
                "Не найдены связанные данные карточки.");
        }

        return new CardViewModel(
            card, series, element, talent);
    }
}