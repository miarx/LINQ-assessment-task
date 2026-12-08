using Npgsql;

public static class DatabaseConfig
{
    public static string GetConnectionString(string database)
    {
        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = "localhost",
            Port = 5432,
            Database = database,
            Username = "postgres",
            Password = Environment.GetEnvironmentVariable("DB_PASSWORD")
                ?? throw new InvalidOperationException("DB_PASSWORD is missing")
        };

        return builder.ConnectionString;
    }
}