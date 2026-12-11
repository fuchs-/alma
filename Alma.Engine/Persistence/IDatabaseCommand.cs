using System.Data;

namespace Alma.Engine.Persistence;

internal interface IDatabaseCommand : IDisposable
{
    IDatabaseCommand AddParameter(string name, object? value);

    int Execute();
    T? ExecuteScalar<T>();
    IDataReader ExecuteQuery();
}
