namespace ShardingDemo.Services;

public class ShardResolver
{
    private readonly IConfiguration _config;

    public ShardResolver(IConfiguration config)
    {
        _config = config;
    }

    public string GetShardConnection(int shardKey)
    {
        int shardId = (shardKey % 2 == 0) ? 1 : 2;

        string? conn = _config.GetConnectionString($"Shard{shardId}");

        if (conn == null)
            throw new Exception($"Connection string Shard{shardId} not found.");

        return conn;
    }
}
