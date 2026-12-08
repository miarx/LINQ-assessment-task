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
            Password = File.ReadAllText("password.txt").Trim()
        };

        return builder.ConnectionString;
    }
}