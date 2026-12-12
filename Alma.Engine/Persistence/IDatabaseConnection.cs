using Alma.Engine.Core;

namespace Alma.Engine.Persistence;

internal interface IDatabaseConnection : IInitializable
{
    void BeginTransaction();
    void Commit();
    void Rollback();
    
    IDatabaseCommand CreateCommand(string command);

    int Execute(string command)
    {
        using var dbCmd = CreateCommand(command);
        return dbCmd.Execute();
    }

    T? ExecuteScalar<T>(string command)
    {
        using var dbCmd = CreateCommand(command);
        return dbCmd.ExecuteScalar<T>();
    }
}
