using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace AniGame.UnitTests.OrmTests.Models;

public class User
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(255)]
    public string Email { get; set; } = string.Empty;

    [Range(0, 130)]
    public int Age { get; set; }

    [NotMapped]
    public IReadOnlyList<Order> Orders { get; set; }
        = Array.Empty<Order>();
    
    [NotMapped]
    public UserProfile? Profile { get; set; }
    
    [NotMapped]
    public IReadOnlyList<Product> Products { get; set; }
        = Array.Empty<Product>();
}