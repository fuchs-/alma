using Alma.Engine.Core;
using Alma.Engine.Persistence.Migrations;
using Alma.Engine.Persistence.Repositories;
using Alma.Engine.Persistence.Sqlite;

namespace Alma.Engine.Persistence;

internal class PersistenceService : IEngineService
{
    private readonly SqliteDatabase _database;
    private readonly IDatabaseConnection _connection;
    
    public WorldMetadataRepository  WorldMetadataRepository { get; }
    public BankAccountRepository BankAccountRepository { get; }
    public BankTransactionRepository BankTransactionRepository { get; }

    public PersistenceService(string databaseFilePath)
    {
        _database = new SqliteDatabase(databaseFilePath);
        _connection = new SqliteDatabaseConnection(_database);
        
        BankAccountRepository = new BankAccountRepository(_connection);
        BankTransactionRepository = new BankTransactionRepository(_connection);
        WorldMetadataRepository = new WorldMetadataRepository(_connection);
    }

    public void Initialize(EngineContext _)
    {
        _database.Initialize();
        _connection.Initialize();
        DatabaseMigrationRunner.Run(_connection);
        
        WorldMetadataRepository.Initialize();
        BankAccountRepository.Initialize();
        BankTransactionRepository.Initialize();
    }

    public void Dispose()
    {
        _connection.Dispose();
    }
}