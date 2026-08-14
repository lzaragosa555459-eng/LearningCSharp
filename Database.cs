using Microsoft.Data.Sqlite;

class Database
{
    private static string connectionString =
        "Data Source=fixflow.db";

    public static SqliteConnection GetConnection()
    {
        Console.WriteLine(
            $"Database location: {Path.GetFullPath("fixflow.db")}"
        );

        return new SqliteConnection(connectionString);
    }
}