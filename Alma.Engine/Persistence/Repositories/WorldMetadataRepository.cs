namespace Alma.Engine.Persistence.Repositories;

internal class WorldMetadataRepository : RepositoryBase
{
    public WorldMetadataRepository(IDatabaseConnection database)
        : base(database) { }

    public bool GetIsInitialized()
    {
        using var command = _database.CreateCommand(
            """
            SELECT Value 
            FROM WorldMetadata
            WHERE Key = 'IsInitialized';
            """
            );
        return command.ExecuteScalar<bool>();
    }

    public void SetInitialized()
    {
        using var command = _database.CreateCommand(
            """
            UPDATE WorldMetadata
            SET Value = 'true'
            WHERE Key = 'IsInitialized';
            """
            );
        command.Execute();
    }
}
