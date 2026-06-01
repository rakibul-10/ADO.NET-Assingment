# MiniOrm — README

MiniOrm is a tiny ADO.NET-based ORM and migration runner used for demoing database mappings and migrations against Postgres.

**Requirements**
- .NET 9 SDK (targeting `net9.0`)
- A running Postgres server (local or remote)
- Environment variable `MINIORM_CONN` pointing to a valid Postgres connection string

**Quick links**
- Project: [MiniOrm](MiniOrm/Program.cs)
- Migrations runner: [MiniOrm.Migrations](MiniOrm.Migrations/Program.cs)
- Type mapping: [MiniOrm/Data/TypeMapper.cs](MiniOrm/Data/TypeMapper.cs)
- Entity metadata & reflection: [MiniOrm/Data/EntityMetadata.cs](MiniOrm/Data/EntityMetadata.cs)
- Attributes: [MiniOrm/Attributes](MiniOrm/Attributes)
- Applied migrations log: [Migrations/__migrations.txt](Migrations/__migrations.txt)

## 1) Postgres setup (example)
1. Install Postgres (or run via Docker):

```bash
# Docker example
docker run --name miniorm-postgres -e POSTGRES_PASSWORD=secret -p 5432:5432 -d postgres:15
```

2. Create a database for the demo (psql or any client):

```sql
CREATE DATABASE miniorm_demo;
```

## 2) Setting `MINIORM_CONN`
MiniOrm reads the Postgres connection string from the environment variable `MINIORM_CONN`.

Example connection string (Postgres / Npgsql):

```
Host=localhost;Port=5432;Database=miniorm_demo;Username=postgres;Password=secret
```

Set the variable for your platform:

- PowerShell (current session):

```powershell
$env:MINIORM_CONN = 'Host=localhost;Port=5432;Database=miniorm_demo;Username=postgres;Password=secret'
```

- PowerShell persistent (Windows):

```powershell
setx MINIORM_CONN "Host=localhost;Port=5432;Database=miniorm_demo;Username=postgres;Password=secret"
# Restart your shell to pick it up
```

- CMD (current session):

```cmd
set MINIORM_CONN=Host=localhost;Port=5432;Database=miniorm_demo;Username=postgres;Password=secret
```

- Bash (Linux/macOS/current session):

```bash
export MINIORM_CONN="Host=localhost;Port=5432;Database=miniorm_demo;Username=postgres;Password=secret"
```

## 3) Running migrations
The migrations runner project applies SQL migrations located in the Migrations folder and tracks applied migrations in `Migrations/__migrations.txt`.

Apply all pending migrations:

```bash
dotnet run --project MiniOrm.Migrations -- migrations apply
```

Check applied migrations:

- Open `Migrations/__migrations.txt` to see which migrations have been applied.
- The migration runner source is at [MiniOrm.Migrations/Commands/MigrationRunner.cs](MiniOrm.Migrations/Commands/MigrationRunner.cs) if you need to check supported commands.

Note: the migrations runner needs `MINIORM_CONN` set in the environment so it can connect to Postgres.

## 4) Running the demo application
The demo application is in the `MiniOrm` project. It will also read `MINIORM_CONN` at runtime.

Run it with:

```bash
dotnet run --project MiniOrm
```

If `MINIORM_CONN` is not set, the app will fail to connect; set the environment variable first.

## 5) Type mapping (how CLR types map to SQL)
Type mapping is implemented in [MiniOrm/Data/TypeMapper.cs](MiniOrm/Data/TypeMapper.cs). The mapper is responsible for converting CLR property types (for example `int`, `string`, `DateTime`, `decimal`, nullable variants, enums, etc.) into SQL column type declarations used in migrations.

To extend or change mappings:

1. Open [MiniOrm/Data/TypeMapper.cs](MiniOrm/Data/TypeMapper.cs).
2. Add or change the mapping logic to return the desired Postgres type string for the CLR type you need (for example `TEXT`, `INTEGER`, `NUMERIC`, `TIMESTAMP WITH TIME ZONE`).

Keep in mind:
- Nullability should be represented in the column definition according to your migration SQL generation.
- Some CLR types (e.g., `Guid`, enums) may require a canonical SQL type or a conversion strategy; update `TypeMapper` accordingly.

## 6) Attribute filtering and metadata
MiniOrm uses reflection and model attributes to control how your POCOs map to database tables and columns.

Key attribute files:
- [MiniOrm/Attributes/TableAttribute.cs](MiniOrm/Attributes/TableAttribute.cs)
- [MiniOrm/Attributes/ColumnAttribute.cs](MiniOrm/Attributes/ColumnAttribute.cs)
- [MiniOrm/Attributes/PrimaryKeyAttribute.cs](MiniOrm/Attributes/PrimaryKeyAttribute.cs)

Entity metadata and discovery lives in [MiniOrm/Data/EntityMetadata.cs](MiniOrm/Data/EntityMetadata.cs). The metadata layer inspects your model classes and their properties, reads attribute metadata, and produces the information used by migrations and SQL generation.

Common usage example:

```csharp
using MiniOrm.Attributes;

[Table("products")]
public class Product
{
    [PrimaryKey]
    public int Id { get; set; }

    [Column("name")]
    public string Name { get; set; }

    [Column("price")]
    public decimal Price { get; set; }
}
```

How attributes affect behavior:
- `TableAttribute` — overrides or specifies the physical table name.
- `ColumnAttribute` — overrides the physical column name.
- `PrimaryKeyAttribute` — marks the property used as the table primary key.

If a property lacks `ColumnAttribute`, the metadata code will typically fall back to the property name and default mappings from `TypeMapper`.

## 7) Troubleshooting
- Connection failures: verify `MINIORM_CONN` and that Postgres accepts connections from your host/port.
- Permissions: make sure the DB user has CREATE/ALTER permissions when applying migrations.
- Migration no-op: check `Migrations/__migrations.txt` to ensure migrations are not already applied.

## 8) Where to look in the code
- Core context + sets: [MiniOrm/Data/DbContext.cs](MiniOrm/Data/DbContext.cs) and [MiniOrm/Data/DbSet.cs](MiniOrm/Data/DbSet.cs)
- Model examples: [MiniOrm/Models](MiniOrm/Models)
- Migration SQL files: [Migrations/Migrations](Migrations/Migrations)

---
If you want, I can also run the migrations locally now or add a sample `docker-compose.yml` to make starting Postgres easier—tell me which you'd prefer.
