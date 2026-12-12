namespace Alma.Engine.Persistence.Repositories;

internal abstract class RepositoryBase
{
    protected readonly IDatabaseConnection _database;

    protected RepositoryBase(IDatabaseConnection database)
    {
        _database = database;
    }
}