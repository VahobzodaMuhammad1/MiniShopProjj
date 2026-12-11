using Npgsql;

namespace Infrastructure.Data;

public static class Database
{
    private readonly static string connectionString = "Host=localhost;Port=5432;Database=Practice;Username=postgres;Password=907708429";
    public static NpgsqlConnection Connection() => new NpgsqlConnection(connectionString);
}
