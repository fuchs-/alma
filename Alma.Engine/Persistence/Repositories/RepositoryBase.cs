using Alma.Engine.Core;

namespace Alma.Engine.Persistence.Repositories;

internal abstract class RepositoryBase : IInitializable
{
    protected readonly IDatabaseConnection _database;

    protected RepositoryBase(IDatabaseConnection database)
    {
        _database = database;
    }

    public virtual void Initialize() { }

    public virtual void Dispose() { }
}
