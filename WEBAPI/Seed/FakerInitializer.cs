using Microsoft.Data.Sqlite;

public class FakerInitializer : IInitializer
{
    private string connectionString;

    public FakerInitializer(string connectionString)
    {
        this.connectionString = connectionString;
    }

    public void Initializer()
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        var command = connection.CreateCommand();

        command.CommandText = @"
        CREATE TABLE IF NOT contacts(
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            name TEXT NOT NULL,
            email TEXT NOT NULL
        );
        ";
        command.ExecuteNonQuery();
        
    }
}