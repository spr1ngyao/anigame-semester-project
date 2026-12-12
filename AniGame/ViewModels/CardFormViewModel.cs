using AniGame.Models;

namespace AniGame.ViewModels;

public record SelectOption(
    int Id,
    string Name,
    bool Selected);

public record CardFormViewModel(
    Card Card,
    IReadOnlyList<SelectOption> SeriesOptions,
    IReadOnlyList<SelectOption> ElementOptions,
    IReadOnlyList<SelectOption> TalentOptions,
    string Title,
    string Action,
    string Error = "")
{
    public bool HasError => !string.IsNullOrEmpty(Error);
}