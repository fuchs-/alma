namespace Alma.Network.Persistence;

internal static class SqliteMigrationRunner
{
    public static void Run(
        SqliteDatabase database, 
        IReadOnlyList<ISqliteMigration> migrations
        )
    {
        using var connection = database.OpenConnection();
        using var command = connection.CreateCommand();

        command.CommandText =
            """
            SELECT Version
            FROM SchemaVersion
            WHERE Id = 1;
            """;

        var version = Convert.ToInt64(command.ExecuteScalar());

        using var transaction = connection.BeginTransaction();
        
        foreach (var migration in migrations)
        {
            if (migration.Version <= version)
                continue;
            
            migration.Up(connection, transaction);
            
            using var versionCommand = connection.CreateCommand();
            versionCommand.Transaction = transaction;
            versionCommand.CommandText =
                """
                UPDATE SchemaVersion
                SET Version = $version
                WHERE Id = 1;
                """;
            
            versionCommand.Parameters.AddWithValue(
                "$version", migration.Version
                );
            versionCommand.ExecuteNonQuery();
            
            version = migration.Version;
        }
        
        transaction.Commit();
    }
}