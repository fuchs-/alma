namespace Alma.Network.Persistence.Migrations;

internal static class DatabaseMigrationRunner
{
    public static void Run(
        IDatabaseConnection database,
        IReadOnlyList<IDatabaseMigration> migrations
        )
    {
        using var command = database.CreateCommand(
            """
            SELECT Version
            FROM SchemaVersion
            WHERE Id = 1;
            """
            );

        var version = command.ExecuteScalar<long>();

        database.BeginTransaction();
        
        foreach (var migration in migrations)
        {
            if (migration.Version <= version)
                continue;
            
            migration.Up(database);
            
            using var versionCommand = database.CreateCommand(
                """
                UPDATE SchemaVersion
                SET Version = @version
                WHERE Id = 1;
                """
                );
            
            versionCommand.AddParameter(
                "@version", 
                migration.Version
                );
            versionCommand.Execute();
            
            version = migration.Version;
        }
        
        database.Commit();
    }
}