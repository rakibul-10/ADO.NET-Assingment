using System.Reflection;

namespace MiniOrm.Data;

public class ColumnMetadata
{
    // Database column name
    public string ColumnName { get; set; }

    // Entity property information
    public PropertyInfo Property { get; set; }

    // Is this the primary key?
    public bool IsPrimaryKey { get; set; }

    // PostgreSQL data type
    public string PostgresType { get; set; }

    // Nullable or not
    public bool IsNullable { get; set; }
}

public class EntityMetadata
{
    // Database table name
    public string TableName { get; set; }

    // All columns of the table
    public List<ColumnMetadata> Columns { get; set; } = new();

    // Returns the primary key column
    public ColumnMetadata PrimaryKey =>
        Columns.First(c => c.IsPrimaryKey);
}