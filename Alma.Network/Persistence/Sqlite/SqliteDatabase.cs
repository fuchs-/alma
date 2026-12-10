using Microsoft.Data.Sqlite;

namespace Alma.Network.Persistence.Sqlite;

internal sealed class SqliteDatabase
{
    private readonly string _connectionString;
    
    public SqliteDatabase(string databasePath)
    {
        var connStringBuilder = new SqliteConnectionStringBuilder
        {
            DataSource = databasePath,
            Mode = SqliteOpenMode.ReadWriteCreate,
            ForeignKeys = true,
        };
        
        _connectionString = connStringBuilder.ToString();
    }
    
    public void Initialize()
    {
        using var connection = OpenConnection();
        using var command =  connection.CreateCommand();

        command.CommandText =
            """
            CREATE TABLE IF NOT EXISTS SchemaVersion
            (
                Id INTEGER PRIMARY KEY CHECK (Id = 1),
                Version INTEGER NOT NULL
            );

            INSERT OR IGNORE INTO SchemaVersion (Id, Version)
            VALUES (1, 0);
            """;
        
        command.ExecuteNonQuery();
    }

    public SqliteConnection OpenConnection()
    {
        var ret = new SqliteConnection(_connectionString);
        ret.Open();
        return ret;
    }
}
