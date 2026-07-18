using Microsoft.Data.Sqlite;
using System.Text;

public class SqliteStorage : IStorage
{

    private readonly string connectionString;

    public SqliteStorage(string connectionString)
    {
        this.connectionString = connectionString;

        EnsureTableCreated();
    }

    public void EnsureTableCreated()
    {
    using var connection = new SqliteConnection(connectionString);
    connection.Open();

    using var command = connection.CreateCommand();
    command.CommandText = @"
        CREATE TABLE IF NOT EXISTS contacts (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            name TEXT NOT NULL,
            email TEXT NOT NULL
        );";
    command.ExecuteNonQuery();
    }
    public List<Contact> GetContacts()
        {
            var contact = new List<Contact>();

            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            var command = connection.CreateCommand();

            command.CommandText = "SELECT * FROM contacts";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
            contact.Add(new Contact(){
                id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Email = reader.GetString(2)
            })
;            }


            return contact;
        }
    public bool Add(Contact contact)
    {

        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        // string sql = new StringBuilder()
        // .Append("INSERT INTO contacts(name,email) VALUES")
        // .Append($"('{contact.Name}', '{contact.Email}');")
        // .ToString();
        string sql = "INSERT INTO contacts(name,email) VALUES (@name, @email);";
        command.CommandText = sql;
        command.Parameters.AddWithValue("@name",contact.Name);
        command.Parameters.AddWithValue("@email",contact.Email);

        System.Console.WriteLine("sql >> " + sql);
        return command.ExecuteNonQuery()>0;
    }
    public bool Remove( int id)
    {
        
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        string sql = "DELETE FROM contacts WHERE id=@id;";
        command.CommandText = sql;
        command.Parameters.AddWithValue("@id",id);

        return command.ExecuteNonQuery()>0;
    }
    public bool UpdateContact(ContactDTO contactDto,int Id)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        string sql =@"
        UPDATE contacts 
        SET name = @name, 
            email = @email 
        WHERE id = @id;";
        command.CommandText = sql;
        command.Parameters.AddWithValue("@name",contactDto.Name);
        command.Parameters.AddWithValue("@email",contactDto.Email);
        command.Parameters.AddWithValue("@id",Id);

        return command.ExecuteNonQuery()>0;
    }

}
   
