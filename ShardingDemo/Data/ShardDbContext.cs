using Microsoft.EntityFrameworkCore;
using ShardingDemo.Models;

namespace ShardingDemo.Data;

public class ShardDbContext : DbContext
{
    private readonly string _connection;

    public ShardDbContext(string connection)
    {
        _connection = connection;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlServer(_connection);
    }

    public DbSet<User> Users { get; set; }
}
