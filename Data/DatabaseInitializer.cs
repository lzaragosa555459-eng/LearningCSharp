using Microsoft.Data.Sqlite;

namespace FixFlowERP.Data;

public static class DatabaseInitializer
{
    public static void Initialize()
    {
        using var connection = Database.GetConnection();

        connection.Open();

        string sql = """
            CREATE TABLE IF NOT EXISTS Customers
            (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Phone TEXT NOT NULL
            );
            """;

        using var command = new SqliteCommand(sql, connection);

        command.ExecuteNonQuery();
    }
}