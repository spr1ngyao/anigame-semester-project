using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;
using Npgsql;
using System.ComponentModel.DataAnnotations.Schema;
using AniGame.ORM.Helpers;

namespace AniGame.ORM;

public sealed class OrmContext : IOrmContext
{
    private readonly string _connectionString;

    public OrmContext(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        _connectionString = connectionString;
    }

    public async Task<IReadOnlyList<T>> GetAllAsync<T>(
        string tableName,
        CancellationToken cancellationToken = default)
        where T : class, new()
    {
        return await ReadAsync<T>(
            tableName, "Id", null, cancellationToken);
    }

    public async Task<T?> GetByIdAsync<T>(
        string tableName,
        int id,
        CancellationToken cancellationToken = default)
        where T : class, new()
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);

        var result = await ReadAsync<T>(
            tableName, "Id", id, cancellationToken);

        return result.Count > 0 ? result[0] : null;
    }

    private async Task<IReadOnlyList<T>> ReadAsync<T>(
        string tableName,
        string filterColumn,
        int? filterValue,
        CancellationToken cancellationToken)
        where T : class, new()
    {
        string safeTableName = EscapeIdentifier(tableName);

        string sql = $"SELECT * FROM {safeTableName}";

        if (filterValue.HasValue)
        {
            string safeColumn = EscapeIdentifier(filterColumn);

            sql += $" WHERE {safeColumn} = @filterValue";
        }

        return await ExecuteReadAsync<T>(
            sql, filterValue, cancellationToken);
    }

    private async Task<IReadOnlyList<T>> ExecuteReadAsync<T>(
        string sql,
        int? filterValue,
        CancellationToken cancellationToken)
        where T : class, new()
    {
        PropertyInfo[] properties = GetMappedProperties<T>();
        
        var result = new List<T>();

        await using var connection =
            new NpgsqlConnection(_connectionString);

        await connection.OpenAsync(cancellationToken);

        await using var command =
            new NpgsqlCommand(sql, connection);

        if (filterValue.HasValue)
        {
            command.Parameters.AddWithValue(
                "@filterValue", filterValue.Value);
        }

        await using var reader =
            await command.ExecuteReaderAsync(cancellationToken);

        var columns = new Dictionary<string, int>(
            StringComparer.OrdinalIgnoreCase);

        for (int index = 0; index < reader.FieldCount; index++)
        {
            columns[reader.GetName(index)] = index;
        }
        
        foreach (PropertyInfo property in properties)
        {
            if (!columns.ContainsKey(property.Name))
            {
                throw new InvalidOperationException(
                    $"Столбец {property.Name} для модели " +
                    $"{typeof(T).Name} не найден.");
            }
        }

        while (await reader.ReadAsync(cancellationToken))
        {
            T entity = new();

            foreach (PropertyInfo property in properties)
            {
                int ordinal = columns[property.Name];

                if (await reader.IsDBNullAsync(
                        ordinal, cancellationToken))
                {
                    if (!AllowsNull(property))
                    {
                        throw new InvalidOperationException(
                            $"Свойство {property.Name} не допускает NULL.");
                    }

                    property.SetValue(entity, null);

                    continue;
                }

                object value = reader.GetValue(ordinal);

                Type targetType =
                    Nullable.GetUnderlyingType(property.PropertyType)
                    ?? property.PropertyType;

                object convertedValue =
                    targetType.IsInstanceOfType(value)
                        ? value
                        : targetType.IsEnum
                            ? Enum.ToObject(targetType, value)
                            : Convert.ChangeType(
                                value,
                                targetType,
                                CultureInfo.InvariantCulture);

                property.SetValue(entity, convertedValue);
            }

            result.Add(entity);
        }

        return result;
    }

    private static string EscapeIdentifier(string identifier)
    {
        if (string.IsNullOrWhiteSpace(identifier) ||
            identifier.Length > 63 ||
            !Regex.IsMatch(
                identifier,
                @"\A[A-Za-z_][A-Za-z0-9_]*\z"))
        {
            throw new ArgumentException(
                "Недопустимое имя SQL-идентификатора.",
                nameof(identifier));
        }

        return $"\"{identifier}\"";
    }

    public async Task<int> InsertAsync<T>(
        string tableName,
        T entity,
        CancellationToken cancellationToken = default)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(entity);
        
        EntityValidator.Validate(entity);

        string safeTableName = EscapeIdentifier(tableName);

        PropertyInfo[] properties = GetDataProperties<T>();

        string columns = string.Join(", ",
            properties.Select(p => EscapeIdentifier(p.Name)));

        string values = string.Join(", ",
            properties.Select((p, index) => $"@p{index}"));

        string sql =
            $"INSERT INTO {safeTableName} ({columns}) VALUES ({values})";

        var parameters = CreateParameters(properties, entity);

        return await ExecuteNonQueryAsync(
            sql, parameters, cancellationToken);
    }

    public async Task<int> UpdateAsync<T>(
        string tableName,
        int id,
        T entity,
        CancellationToken cancellationToken = default)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        
        EntityValidator.Validate(entity);

        string safeTableName = EscapeIdentifier(tableName);

        PropertyInfo[] properties = GetDataProperties<T>();

        string assignments = string.Join(", ",
            properties.Select((p, index) =>
                $"{EscapeIdentifier(p.Name)} = @p{index}"));

        string sql =
            $"UPDATE {safeTableName} SET {assignments} WHERE \"Id\" = @id";

        var parameters = CreateParameters(properties, entity);

        parameters.Add(new NpgsqlParameter("id", id));

        return await ExecuteNonQueryAsync(
            sql, parameters, cancellationToken);
    }

    public async Task<int> DeleteAsync(
        string tableName,
        int id,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);

        string safeTableName = EscapeIdentifier(tableName);

        string sql =
            $"DELETE FROM {safeTableName} WHERE \"Id\" = @id";

        var parameters = new List<NpgsqlParameter>
        {
            new NpgsqlParameter("id", id)
        };

        return await ExecuteNonQueryAsync(
            sql, parameters, cancellationToken);
    }
    
    private static PropertyInfo[] GetDataProperties<T>()
    {
        PropertyInfo[] properties = GetMappedProperties<T>()
            .Where(property => property.Name != "Id")
            .ToArray();

        if (properties.Length == 0)
        {
            throw new InvalidOperationException(
                "Модель не содержит свойств для записи в базу данных.");
        }

        return properties;
    }
    
    private static List<NpgsqlParameter> CreateParameters<T>(
        PropertyInfo[] properties,
        T entity)
    {
        var parameters = new List<NpgsqlParameter>();

        for (int index = 0; index < properties.Length; index++)
        {
            object? value = properties[index].GetValue(entity);
            
            if (value is null && !AllowsNull(properties[index]))
            {
                throw new InvalidOperationException(
                    $"Свойство {properties[index].Name} не допускает NULL.");
            }

            if (value is Enum)
            {
                value = Convert.ChangeType(
                    value,
                    Enum.GetUnderlyingType(value.GetType()),
                    CultureInfo.InvariantCulture);
            }

            var parameter = new NpgsqlParameter
            {
                ParameterName = $"p{index}",
                Value = value ?? DBNull.Value
            };

            if (value is null)
            {
                parameter.NpgsqlDbType =
                    NpgsqlTypes.NpgsqlDbType.Unknown;
            }

            parameters.Add(parameter);
        }

        return parameters;
    }
    
    private async Task<int> ExecuteNonQueryAsync(
        string sql,
        List<NpgsqlParameter> parameters,
        CancellationToken cancellationToken)
    {
        await using var connection =
            new NpgsqlConnection(_connectionString);

        await connection.OpenAsync(cancellationToken);

        await using var command =
            new NpgsqlCommand(sql, connection);

        command.Parameters.AddRange(parameters.ToArray());

        return await command.ExecuteNonQueryAsync(
            cancellationToken);
    }
    
    public async Task<IReadOnlyList<T>> GetByForeignKeyAsync<T>(
        string tableName,
        string foreignKeyColumn,
        int foreignKey,
        CancellationToken cancellationToken = default)
        where T : class, new()
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(foreignKey);

        return await ReadAsync<T>(
            tableName,
            foreignKeyColumn,
            foreignKey,
            cancellationToken);
    }
    
    public async Task<T?> GetSingleByForeignKeyAsync<T>(
        string tableName,
        string foreignKeyColumn,
        int foreignKey,
        CancellationToken cancellationToken = default)
        where T : class, new()
    {
        var result = await GetByForeignKeyAsync<T>(
            tableName,
            foreignKeyColumn,
            foreignKey,
            cancellationToken);

        return result.SingleOrDefault();
    }
    
    public async Task<IReadOnlyList<T>> GetManyToManyAsync<T>(
        string targetTable,
        string junctionTable,
        string sourceForeignKey,
        string targetForeignKey,
        int sourceId,
        CancellationToken cancellationToken = default)
        where T : class, new()
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sourceId);

        string safeTargetTable = EscapeIdentifier(targetTable);
        string safeJunctionTable = EscapeIdentifier(junctionTable);
        string safeSourceKey = EscapeIdentifier(sourceForeignKey);
        string safeTargetKey = EscapeIdentifier(targetForeignKey);

        string sql = $"""
                      SELECT t.*
                      FROM {safeTargetTable} AS t
                      WHERE EXISTS
                      (
                          SELECT 1
                          FROM {safeJunctionTable} AS j
                          WHERE j.{safeSourceKey} = @filterValue
                          AND j.{safeTargetKey} = t."Id"
                      )
                      """;

        return await ExecuteReadAsync<T>(
            sql, sourceId, cancellationToken);
    }
    
    private static PropertyInfo[] GetMappedProperties<T>()
    {
        PropertyInfo[] properties = typeof(T)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(property =>
                property.GetMethod?.IsPublic == true &&
                property.SetMethod?.IsPublic == true &&
                property.GetIndexParameters().Length == 0 &&
                !property.IsDefined(typeof(NotMappedAttribute)))
            .ToArray();

        var idProperty = properties.FirstOrDefault(
            property => property.Name == "Id");

        if (idProperty is null ||
            idProperty.PropertyType != typeof(int))
        {
            throw new InvalidOperationException(
                $"Модель {typeof(T).Name} должна содержать " +
                "свойство Id типа int.");
        }

        return properties;
    }
    
    private static bool AllowsNull(PropertyInfo property)
    {
        Type type = property.PropertyType;

        if (type.IsValueType)
        {
            return Nullable.GetUnderlyingType(type) != null;
        }

        var context = new NullabilityInfoContext();

        return context.Create(property).WriteState
               != NullabilityState.NotNull;
    }
}