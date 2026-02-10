namespace ShardingDemo.Services;
using ShardingDemo.Models;

public interface IAuthService
{
    Task<string> CreateUser(User user);
    Task<User?> GetUser(User request);
}
