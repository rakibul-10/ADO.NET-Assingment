using MiniOrm;
using MiniOrm.Models;

var connStr = Environment.GetEnvironmentVariable("MINIORM_CONN")?.Trim();

if (string.IsNullOrWhiteSpace(connStr))
{
    Console.WriteLine("ERROR: Environment variable MINIORM_CONN is not set.");
    Console.WriteLine("Set MINIORM_CONN to a valid PostgreSQL connection string before running.");
    Console.WriteLine("Example:");
    Console.WriteLine("  $env:MINIORM_CONN=\"Host=localhost;Database=miniorm;Username=postgres;Password=postgres\"");
    return;
}

using var db = new AppDbContext(connStr);

Console.WriteLine("=== MINI ORM DEMO ===");

var product = new Product
{
    Name = "Keyboard",
    Price = 89.99m,
    Discount = null,
    InStock = true
};

int id = db.Products.Insert(product);

Console.WriteLine($"Inserted Product Id={id}");

var found = db.Products.FindById(id);

Console.WriteLine(
    $"Found => {found.Name}, Price={found.Price}, Discount={found.Discount}");

found.Price = 79.99m;
found.Discount = 5.00m;

db.Products.Update(found);

Console.WriteLine("Updated product");

var all = db.Products.GetAll();

foreach (var p in all)
{
    Console.WriteLine($"{p.Id} {p.Name}");
}

db.Products.Delete(id);

Console.WriteLine("Deleted product");