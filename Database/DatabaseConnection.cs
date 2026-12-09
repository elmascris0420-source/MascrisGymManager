using Microsoft.Data.Sqlite;

namespace MascrisGymManager.Database;

public class DatabaseConnection
{
    private readonly string _connectionString =
        "Data Source=gimnasio.db;Foreign Keys=True";

    public SqliteConnection GetConnection()
    {
        return new SqliteConnection(_connectionString);
    }
}