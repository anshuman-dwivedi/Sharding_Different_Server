using Microsoft.EntityFrameworkCore;
using ShardingDemo.Data;
using ShardingDemo.Models;

namespace ShardingDemo.Services;

public class AuthServices : IAuthService
{
    private readonly IConfiguration _config;
    private readonly ShardResolver _resolver;

    public AuthServices(IConfiguration config, ShardResolver resolver)
    {
        _config = config;
        _resolver = resolver;
    }

    public async Task<string> CreateUser(User user)
    {
        string conn = _resolver.GetShardConnection(user.ShardKey);

        using var db = new ShardDbContext(conn);

        db.Users.Add(user);
        await db.SaveChangesAsync();

        return $"User created in shard using: {conn}";
    }

    public async Task<User?> GetUser(User request)
    {
        string conn = _resolver.GetShardConnection(request.ShardKey);

        using var db = new ShardDbContext(conn);

        return await db.Users
    .Where(x => x.Email == request.Email)
    .FirstOrDefaultAsync();

    }
}
