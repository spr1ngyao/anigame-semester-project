using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using AniGame.Models;
using AniGame.Repositories;
using AniGame.ViewModels;
using Npgsql;

namespace AniGame.Services;

public class AdminService
{
    private readonly CardRepository _cardRepository;
    private readonly SeriesRepository _seriesRepository;
    private readonly ElementRepository _elementRepository;
    private readonly TalentRepository _talentRepository;

    public AdminService(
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

    public async Task<AdminCatalogViewModel> GetCatalogAsync()
    {
        var cards = await _cardRepository.GetAllAsync();

        return new AdminCatalogViewModel(
            cards.OrderBy(card => card.Id).ToList());
    }

    public async Task<CardFormViewModel> GetFormAsync(
        Card card,
        string title,
        string action,
        string error = "")
    {
        var series = await _seriesRepository.GetAllAsync();
        var elements = await _elementRepository.GetAllAsync();
        var talents = await _talentRepository.GetAllAsync();

        return new CardFormViewModel(
            card,

            series.OrderBy(s => s.Name)
                .Select(s => new SelectOption(
                    s.Id, s.Name, s.Id == card.SeriesId))
                .ToList(),

            elements.OrderBy(e => e.Name)
                .Select(e => new SelectOption(
                    e.Id, e.Name, e.Id == card.ElementId))
                .ToList(),

            talents.OrderBy(t => t.Name)
                .Select(t => new SelectOption(
                    t.Id, t.Name, t.Id == card.TalentId))
                .ToList(),

            title,
            action,
            error);
    }

    public async Task<string?> CreateAsync(Card card)
    {
        string? error = await ValidateCardAsync(card);

        if (error != null)
        {
            return error;
        }

        try
        {
            int affectedRows =
                await _cardRepository.InsertAsync(card);

            return affectedRows > 0
                ? null
                : "Failed to create card.";
        }
        catch (PostgresException ex)
            when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            return "A card with this Original ID already exists.";
        }
        catch (PostgresException ex)
            when (ex.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            return "Invalid series, element or talent.";
        }
    }

    public Task<Card?> GetByIdAsync(int id)
    {
        return _cardRepository.GetByIdAsync(id);
    }

    public async Task<string?> UpdateAsync(Card card)
    {
        string? error = await ValidateCardAsync(card);

        if (error != null)
        {
            return error;
        }

        try
        {
            int affectedRows =
                await _cardRepository.UpdateAsync(card.Id, card);

            return affectedRows > 0
                ? null
                : "Card not found.";
        }
        catch (PostgresException ex)
            when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            return "A card with this Original ID already exists.";
        }
        catch (PostgresException ex)
            when (ex.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            return "Invalid series, element or talent.";
        }
    }
    
    public Task<int> DeleteAsync(int id)
    {
        return _cardRepository.DeleteAsync(id);
    }
    
    private async Task<string?> ValidateCardAsync(Card card)
    {
        var errors = new List<ValidationResult>();

        bool isValid = Validator.TryValidateObject(
            card,
            new ValidationContext(card),
            errors,
            validateAllProperties: true);

        if (!isValid)
        {
            return errors[0].ErrorMessage ?? "Invalid card data.";
        }

        if (!Regex.IsMatch(
                card.ImageUrl,
                @"\A/images/cards/[a-zA-Z0-9_-]+\.(png|jpg|jpeg|webp|avif)\z"))
        {
            return "Invalid image path.";
        }

        if ((long)card.Hp + card.Atk + card.Def + card.Spd
            > int.MaxValue)
        {
            return "Total stats are too high.";
        }

        if (await _seriesRepository.GetByIdAsync(card.SeriesId) == null)
        {
            return "Invalid series.";
        }

        if (await _elementRepository.GetByIdAsync(card.ElementId) == null)
        {
            return "Invalid element.";
        }

        if (await _talentRepository.GetByIdAsync(card.TalentId) == null)
        {
            return "Invalid talent.";
        }

        return null;
    }
}