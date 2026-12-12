using AniGame.Models;

namespace AniGame.ViewModels;

public record AdminCatalogViewModel(
    IReadOnlyList<Card> Cards)
{
    public int Count => Cards.Count;
}