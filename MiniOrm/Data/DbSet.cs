using Npgsql;

namespace MiniOrm.Data;

public class DbSet<T> where T : new()
{
    private readonly DbContext _context;

    private readonly EntityMetadata _metadata;

    public DbSet(DbContext context)
    {
        _context = context;
        _metadata = TypeMapper.GetMetadata<T>();
    }

    public int Insert(T entity)
    {
        var cols = _metadata.Columns
            .Where(c => !c.IsPrimaryKey)
            .ToList();

        string columnNames =
            string.Join(", ", cols.Select(c => c.ColumnName));

        string paramNames =
            string.Join(", ", cols.Select(c => "@" + c.ColumnName));

        string sql =
            $"INSERT INTO {_metadata.TableName} ({columnNames}) " +
            $"VALUES ({paramNames}) RETURNING {_metadata.PrimaryKey.ColumnName}";

        using var cmd = new NpgsqlCommand(sql, _context.Connection);

        foreach (var col in cols)
        {
            object value =
                col.Property.GetValue(entity) ?? DBNull.Value;

            cmd.Parameters.AddWithValue(
                "@" + col.ColumnName,
                value);
        }

        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public T? FindById(int id)
    {
        string sql =
            $"SELECT * FROM {_metadata.TableName} " +
            $"WHERE {_metadata.PrimaryKey.ColumnName}=@id";

        using var cmd = new NpgsqlCommand(sql, _context.Connection);

        cmd.Parameters.AddWithValue("@id", id);

        using var reader = cmd.ExecuteReader();

        if (!reader.Read())
            return default;

        T entity = new();

        MapEntity(reader, entity);

        return entity;
    }

    public IEnumerable<T> GetAll()
    {
        List<T> list = new();

        string sql = $"SELECT * FROM {_metadata.TableName}";

        using var cmd = new NpgsqlCommand(sql, _context.Connection);

        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            T entity = new();

            MapEntity(reader, entity);

            list.Add(entity);
        }

        return list;
    }

    public void Update(T entity)
    {
        var cols = _metadata.Columns
            .Where(c => !c.IsPrimaryKey)
            .ToList();

        string setClause =
            string.Join(", ",
                cols.Select(c => $"{c.ColumnName}=@{c.ColumnName}"));

        string sql =
            $"UPDATE {_metadata.TableName} SET {setClause} " +
            $"WHERE {_metadata.PrimaryKey.ColumnName}=@id";

        using var cmd = new NpgsqlCommand(sql, _context.Connection);

        foreach (var col in cols)
        {
            object value =
                col.Property.GetValue(entity) ?? DBNull.Value;

            cmd.Parameters.AddWithValue(
                "@" + col.ColumnName,
                value);
        }

        var pkValue =
            _metadata.PrimaryKey.Property.GetValue(entity);

        cmd.Parameters.AddWithValue("@id", pkValue);

        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        string sql =
            $"DELETE FROM {_metadata.TableName} " +
            $"WHERE {_metadata.PrimaryKey.ColumnName}=@id";

        using var cmd = new NpgsqlCommand(sql, _context.Connection);

        cmd.Parameters.AddWithValue("@id", id);

        cmd.ExecuteNonQuery();
    }

    private void MapEntity(NpgsqlDataReader reader, T entity)
    {
        foreach (var col in _metadata.Columns)
        {
            object value = reader[col.ColumnName];

            if (value == DBNull.Value)
                value = null;

            col.Property.SetValue(entity, value);
        }
    }
}