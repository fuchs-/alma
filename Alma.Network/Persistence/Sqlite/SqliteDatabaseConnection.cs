using Microsoft.Data.Sqlite;

namespace Alma.Network.Persistence.Sqlite;

internal sealed class SqliteDatabaseConnection
    : IDatabaseConnection
{
    private readonly SqliteConnection _connection;
    
    private SqliteTransaction? _transaction;
    
    public SqliteDatabaseConnection(SqliteDatabase database)
    {
        _connection = database.OpenConnection();
    }
    
    public void Dispose()
    {
        _transaction?.Dispose();
        _connection.Dispose();
    }

    public void BeginTransaction()
    {
        
        if (_transaction is not null)
            throw new InvalidOperationException(
                "A transaction is already active."
                );
              
        _transaction =  _connection.BeginTransaction();
    }

    public void Commit()
    {
        if (_transaction is null)
            throw new InvalidOperationException(
                "No active transaction."
                );
        try
        {
            _transaction.Commit();
        }
        finally
        {
            _transaction.Dispose();
            _transaction = null;
        }
    }

    public void Rollback()
    {
        if (_transaction is null)
            throw new InvalidOperationException(
                "No active transaction."
            );
        try
        {
            _transaction.Rollback();
        }
        finally
        {
            _transaction.Dispose();
            _transaction = null;
        }
    }

    public IDatabaseCommand CreateCommand(string command)
        => new SqliteDatabaseCommand(_connection, command, _transaction);
}
