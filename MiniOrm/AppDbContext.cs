using MiniOrm.Data;
using MiniOrm.Models;

namespace MiniOrm;

public class AppDbContext : DbContext
{
    public DbSet<Product> Products { get; set; }

    public DbSet<Order> Orders { get; set; }

    public AppDbContext(string connStr)
        : base(connStr)
    {
    }
}