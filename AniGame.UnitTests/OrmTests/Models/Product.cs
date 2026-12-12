using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace AniGame.UnitTests.OrmTests.Models;

public class Product
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "99999999.99",
        ParseLimitsInInvariantCulture = true)]
    public decimal Price { get; set; }

    [NotMapped]
    public IReadOnlyList<User> Users { get; set; }
        = Array.Empty<User>();
}