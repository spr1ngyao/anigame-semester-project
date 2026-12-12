using System.ComponentModel.DataAnnotations;

namespace AniGame.Models;

public class Card
{
    public int Id { get; set; }

    [Range(1, int.MaxValue)]
    public int OriginalId { get; set; }

    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    public int SeriesId { get; set; }
    public int ElementId { get; set; }
    public int TalentId { get; set; }

    [Required]
    public string ImageUrl { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int Hp { get; set; }

    [Range(1, int.MaxValue)]
    public int Atk { get; set; }

    [Range(1, int.MaxValue)]
    public int Def { get; set; }

    [Range(1, int.MaxValue)]
    public int Spd { get; set; }

    [Required]
    public string TalentDescription { get; set; } = string.Empty;

    public string? Quote { get; set; }

    [StringLength(200)]
    public string? Artist { get; set; }

    public bool IsLatestPatch { get; set; }

    public int Total => Hp + Atk + Def + Spd;
}