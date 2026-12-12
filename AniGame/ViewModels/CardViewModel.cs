using AniGame.Models;

namespace AniGame.ViewModels;

public record CardViewModel(
    Card Card,
    Series Series,
    Element Element,
    Talent Talent)
{
    public bool HasQuote =>
        !string.IsNullOrWhiteSpace(Card.Quote);

    public bool HasArtist =>
        !string.IsNullOrWhiteSpace(Card.Artist);

    public bool HasQuoteOrArtist => HasQuote || HasArtist;

    public bool HasTalentIcon =>
        !string.IsNullOrWhiteSpace(Talent.IconUrl);

    public string TalentType =>
        Talent.IsPassive ? "PSV" : "ACT";

    public string TalentText =>
        Card.TalentDescription.Replace("__", "");
}