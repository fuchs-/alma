using Alma.Engine.Banking;
using Alma.Engine.Core;
using Alma.Engine.Network;
using Alma.Engine.Persistence.Migrations;
using Alma.Engine.Persistence.Repositories;
using Alma.Engine.Persistence.Sqlite;

namespace Alma.Engine.Persistence;

internal class PersistenceService : IEngineService
{
    private readonly SqliteDatabase _database;
    private IDatabaseConnection _connection;
    
    public IBankAccountRepository BankAccountRepository { get; private set; }
    public IBankTransactionRepository BankTransactionRepository { get; private set; }
    public WorldMetadataRepository  WorldMetadataRepository { get; private set; }

    public PersistenceService(string databaseFilePath)
    {
        _database = new SqliteDatabase(databaseFilePath);
        _connection = new SqliteDatabaseConnection(_database);
        
        BankAccountRepository = new BankAccountRepository(_connection);
        BankTransactionRepository = new BankTransactionRepository(_connection);
        WorldMetadataRepository = new WorldMetadataRepository(_connection);
    }

    public void Initialize()
    {
        _database.Initialize();
        _connection.Initialize();
        DatabaseMigrationRunner.Run(_connection);
    }

    public void Dispose()
    {
        _connection.Dispose();
    }
}