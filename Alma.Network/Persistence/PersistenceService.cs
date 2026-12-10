using Alma.Network.Banking;
using Alma.Network.Core;
using Alma.Network.Persistence.Migrations;
using Alma.Network.Persistence.Repositories;
using Alma.Network.Persistence.Sqlite;

namespace Alma.Network.Persistence;

internal class PersistenceService : INetworkService
{
    private static readonly string DatabasePath = "alma.db";
    
    private readonly SqliteDatabase _database 
        = new SqliteDatabase(DatabasePath);

    private IDatabaseConnection? _connection;
    
    public IBankAccountRepository? BankAccountRepository { get; private set; }
    public IBankTransactionRepository? BankTransactionRepository { get; private set; }

    public void Initialize(INetworkServiceContext context)
    {
        _database.Initialize();
        _connection = new SqliteDatabaseConnection(_database);
        
        DatabaseMigrationRunner.Run(_connection);

        BankAccountRepository = new BankAccountRepository(_connection);
        BankTransactionRepository = new BankTransactionRepository(_connection);
    }

    public void Dispose()
    {
        _connection?.Dispose();
    }
}