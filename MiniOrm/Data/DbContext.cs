using Npgsql;

namespace MiniOrm.Data;

public abstract class DbContext : IDisposable
{
    private readonly NpgsqlConnection _connection;

    public NpgsqlConnection Connection => _connection;

    protected DbContext(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("The database connection string must be provided.", nameof(connectionString));
        }

        _connection = new NpgsqlConnection(connectionString);

        _connection.Open();

        RegisterDbSets();
    }

    private void RegisterDbSets()
    {
        var properties = GetType().GetProperties();

        foreach (var prop in properties)
        {
            if (prop.PropertyType.IsGenericType &&
                prop.PropertyType.GetGenericTypeDefinition() == typeof(DbSet<>))
            {
                var entityType = prop.PropertyType.GetGenericArguments()[0];

                var dbSet =
                    Activator.CreateInstance(
                        typeof(DbSet<>).MakeGenericType(entityType),
                        this);

                prop.SetValue(this, dbSet);
            }
        }
    }

    public void Dispose()
    {
        _connection.Close();
        _connection.Dispose();
    }
}