using System.ComponentModel.DataAnnotations;

namespace AniGame.ORM.Helpers;

internal static class EntityValidator
{
    public static void Validate<T>(T entity)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(entity);

        var context = new ValidationContext(entity);

        Validator.ValidateObject(
            entity,
            context,
            validateAllProperties: true);
    }
}