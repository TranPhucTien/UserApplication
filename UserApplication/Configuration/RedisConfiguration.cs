namespace UserApplication.Configuration;

public class RedisConfiguration
{
    public const string ConfigName = "Redis";

    public bool Enabled { get; set; }

    public string? ConnectionString { get; set; }
}