using AniGame.Models;

namespace AniGame.ViewModels;

public record CatalogViewModel(
    IReadOnlyList<CardViewModel> Cards,
    IReadOnlyList<Series> SeriesOptions,
    IReadOnlyList<Element> ElementOptions,
    string Search,
    string SelectedSeries,
    string SelectedElement,
    string Sort,
    bool LatestOnly)
{
    public int Count => Cards.Count;
}