using MiniOrm.Migrations.Commands;

var argsList = Environment.GetCommandLineArgs();

string connStr = Environment.GetEnvironmentVariable("MINIORM_CONN");

if (argsList.Length < 3)
{
    Console.WriteLine("Usage:");
    Console.WriteLine("migrations add <name>");
    Console.WriteLine("migrations apply");
    Console.WriteLine("migrations list");
    Console.WriteLine("migrations rollback");
    return;
}

string command = argsList[2];

switch (command)
{
    case "add":
        MigrationRunner.Add(argsList[3]);
        break;

    case "apply":
        MigrationRunner.Apply(connStr);
        break;

    case "list":
        MigrationRunner.List();
        break;

    case "rollback":
        MigrationRunner.Rollback(connStr);
        break;

    default:
        Console.WriteLine("Unknown command");
        break;
}