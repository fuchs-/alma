namespace Alma.Engine.Persistence.Migrations;

internal static class DatabaseMigrationRunner
{
    public static void Run(IDatabaseConnection database)
    {
        using var command = database.CreateCommand(
            """
            SELECT Version
            FROM SchemaVersion
            WHERE Id = 1;
            """
            );

        var version = command.ExecuteScalar<long>();
        
        foreach (var migration in GetMigrations())
        {
            if (migration.Version <= version)
                continue;
            
            try
            {
                database.BeginTransaction();
                
                migration.Up(database);

                UpdateVersion(database, migration.Version);

                database.Commit();
                version = migration.Version;
            }
            catch
            {
                database.Rollback();
                throw;
            }
        }
    }

    private static void UpdateVersion(
        IDatabaseConnection database, 
        int version
        )
    {
        using var command = database.CreateCommand(
            """
            UPDATE SchemaVersion
            SET Version = @version
            WHERE Id = 1;
            """
        );

        command.AddParameter(
            "@version",
            version
        );
        command.Execute();
    }

    private static IEnumerable<IDatabaseMigration> GetMigrations()
    {
        yield return new Migration001();
    }
}