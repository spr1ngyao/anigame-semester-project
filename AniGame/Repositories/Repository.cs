using AniGame.ORM;

namespace AniGame.Repositories;

public abstract class Repository<T> where T : class, new()
{
    protected readonly IOrmContext Orm;
    protected readonly string TableName;

    protected Repository(IOrmContext orm, string tableName)
    {
        Orm = orm;
        TableName = tableName;
    }

    public Task<IReadOnlyList<T>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return Orm.GetAllAsync<T>(
            TableName, cancellationToken);
    }

    public Task<T?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return Orm.GetByIdAsync<T>(
            TableName, id, cancellationToken);
    }

    public Task<int> InsertAsync(
        T entity,
        CancellationToken cancellationToken = default)
    {
        return Orm.InsertAsync(
            TableName, entity, cancellationToken);
    }

    public Task<int> UpdateAsync(
        int id,
        T entity,
        CancellationToken cancellationToken = default)
    {
        return Orm.UpdateAsync(
            TableName, id, entity, cancellationToken);
    }

    public Task<int> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return Orm.DeleteAsync(
            TableName, id, cancellationToken);
    }
}