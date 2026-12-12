using System.ComponentModel.DataAnnotations;

namespace AniGame.Models;

public class Element
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string Symbol { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^#[0-9A-Fa-f]{6}$")]
    public string ColorHex { get; set; } = string.Empty;
}