using System.Reflection;
using MiniOrm.Attributes;

namespace MiniOrm.Data;

public static class TypeMapper
{
    public static EntityMetadata GetMetadata<T>()
    {
        var type = typeof(T);

        var tableAttr = type.GetCustomAttribute<TableAttribute>();

        if (tableAttr == null)
            throw new Exception("Missing Table attribute");

        var metadata = new EntityMetadata
        {
            TableName = tableAttr.Name
        };

        foreach (var prop in type.GetProperties())
        {
            var pkAttr = prop.GetCustomAttribute<PrimaryKeyAttribute>();
            var colAttr = prop.GetCustomAttribute<ColumnAttribute>();

            if (pkAttr == null && colAttr == null)
                continue;

            bool isPrimaryKey = pkAttr != null;

            string columnName =
                isPrimaryKey
                ? prop.Name.ToLower()
                : colAttr.Name;

            Type propertyType = prop.PropertyType;

            Type underlying =
                Nullable.GetUnderlyingType(propertyType);

            bool isNullable =
                underlying != null ||
                (!propertyType.IsValueType);

            Type actualType = underlying ?? propertyType;

            string pgType = GetPostgresType(actualType, isPrimaryKey);

            metadata.Columns.Add(new ColumnMetadata
            {
                ColumnName = columnName,
                Property = prop,
                IsPrimaryKey = isPrimaryKey,
                PostgresType = pgType,
                IsNullable = isNullable
            });
        }

        return metadata;
    }

    private static string GetPostgresType(Type type, bool isPk)
    {
        if (type == typeof(int))
            return isPk ? "SERIAL" : "INTEGER";

        if (type == typeof(long))
            return "BIGINT";

        if (type == typeof(float))
            return "REAL";

        if (type == typeof(double))
            return "DOUBLE PRECISION";

        if (type == typeof(decimal))
            return "NUMERIC";

        if (type == typeof(bool))
            return "BOOLEAN";

        if (type == typeof(DateTime))
            return "TIMESTAMP";

        if (type == typeof(Guid))
            return "UUID";

        if (type == typeof(string))
            return "TEXT";

        throw new Exception($"Unsupported type {type.Name}");
    }
}