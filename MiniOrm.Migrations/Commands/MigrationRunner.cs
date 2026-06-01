using System.Text;

namespace MiniOrm.Migrations.Commands;

public class MigrationRunner
{
    private static string folder = "Migrations";
    private static string trackerFile = Path.Combine(folder, "__migrations.txt");

    // ---------------------------
    // ADD MIGRATION
    // ---------------------------
    public static void Add(string name)
    {
        Directory.CreateDirectory(folder);

        string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");

        string fileName = $"{timestamp}_{name}.sql";

        string path = Path.Combine(folder, fileName);

        string content =
$@"-- up
-- WRITE CREATE TABLE OR ALTER TABLE HERE

-- down
-- WRITE DROP TABLE OR ROLLBACK HERE
";

        File.WriteAllText(path, content);

        Console.WriteLine($"Migration created: {fileName}");
    }

    // ---------------------------
    // LIST MIGRATIONS
    // ---------------------------
    public static void List()
    {
        if (!Directory.Exists(folder))
        {
            Console.WriteLine("No migrations found");
            return;
        }

        var files = Directory.GetFiles(folder, "*.sql");

        var applied = LoadApplied();

        foreach (var file in files)
        {
            string name = Path.GetFileName(file);

            string status = applied.Contains(name)
                ? "[APPLIED]"
                : "[PENDING]";

            Console.WriteLine($"{status} {name}");
        }
    }

    // ---------------------------
    // APPLY MIGRATIONS
    // ---------------------------
    public static void Apply(string connStr)
    {
        Directory.CreateDirectory(folder);

        var applied = LoadApplied();

        var files = Directory.GetFiles(folder, "*.sql")
                        .OrderBy(f => f)
                        .ToList();

        foreach (var file in files)
        {
            string name = Path.GetFileName(file);

            if (applied.Contains(name))
                continue;

            string sql = File.ReadAllText(file);

            string upSql = ExtractUp(sql);

            Execute(connStr, upSql);

            File.AppendAllText(trackerFile, name + Environment.NewLine);

            Console.WriteLine($"Applied: {name}");
        }
    }

    // ---------------------------
    // ROLLBACK LAST
    // ---------------------------
    public static void Rollback(string connStr)
    {
        var applied = LoadApplied();

        if (applied.Count == 0)
        {
            Console.WriteLine("No migrations to rollback");
            return;
        }

        string last = applied.Last();

        string path = Path.Combine(folder, last);

        string sql = File.ReadAllText(path);

        string downSql = ExtractDown(sql);

        Execute(connStr, downSql);

        applied.Remove(last);

        File.WriteAllLines(trackerFile, applied);

        Console.WriteLine($"Rolled back: {last}");
    }

    // ---------------------------
    // HELPERS
    // ---------------------------
    private static List<string> LoadApplied()
    {
        if (!File.Exists(trackerFile))
            return new List<string>();

        return File.ReadAllLines(trackerFile)
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .ToList();
    }

    private static string ExtractUp(string sql)
    {
        var parts = sql.Split("-- down");

        return parts[0].Replace("-- up", "").Trim();
    }

    private static string ExtractDown(string sql)
    {
        var parts = sql.Split("-- down");

        return parts.Length > 1 ? parts[1].Trim() : "";
    }

    private static void Execute(string connStr, string sql)
    {
        using var conn = new Npgsql.NpgsqlConnection(connStr);
        conn.Open();

        using var cmd = new Npgsql.NpgsqlCommand(sql, conn);
        cmd.ExecuteNonQuery();
    }
}