namespace Alma.Network.Persistence.Sqlite;

internal sealed class SqliteDatabaseInitializer(SqliteDatabase database)
{
    private readonly SqliteDatabase _database = database;

    public void Initialize()
    {
        var connection = _database.OpenConnection();
        var command =  connection.CreateCommand();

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
}