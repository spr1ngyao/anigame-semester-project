using System.ComponentModel.DataAnnotations;

namespace AniGame.Models;

public class Talent
{
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    public bool IsPassive { get; set; }

    public string? IconUrl { get; set; }
}