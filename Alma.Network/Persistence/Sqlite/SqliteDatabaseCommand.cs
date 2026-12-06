using System.Data;
using Microsoft.Data.Sqlite;

namespace Alma.Network.Persistence.Sqlite;

internal sealed class SqliteDatabaseCommand
    : IDatabaseCommand
{
    private readonly SqliteCommand _command;

    public SqliteDatabaseCommand(
        SqliteConnection connection,
        string sql,
        SqliteTransaction? transaction
        )
    {
        _command = connection.CreateCommand();
        _command.CommandText = sql;
        _command.Transaction = transaction;
    }
    
    public void Dispose()
    {
        _command.Dispose();
    }

    public IDatabaseCommand AddParameter(string name, object? value)
    {
        _command.Parameters.AddWithValue(name, value ?? DBNull.Value);
        return this;
    }

    public int Execute()
        => _command.ExecuteNonQuery();

    public T? ExecuteScalar<T>()
    {
        var result = _command.ExecuteScalar();

        if (result is null or DBNull)
            return default;
        
        return (T)Convert.ChangeType(
            result,
            Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T));
    }

    public IDataReader ExecuteQuery()
        => _command.ExecuteReader();
}