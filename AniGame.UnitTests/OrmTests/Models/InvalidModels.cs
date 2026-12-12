#nullable enable

namespace AniGame.UnitTests.OrmTests.Models;

public class ModelWithoutId
{
    public string Name { get; set; } = string.Empty;
}

public class ModelWithOnlyId
{
    public int Id { get; set; }
}

public class StrictUserProfile
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
}