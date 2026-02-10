namespace ShardingDemo.Models;

public class User
{
    public int UserId { get; set; }
    public int ShardKey { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
}
