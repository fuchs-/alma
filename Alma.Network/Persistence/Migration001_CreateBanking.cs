using Microsoft.Data.Sqlite;

namespace Alma.Network.Persistence;

public class Migration001_CreateBanking : ISqliteMigration
{
    public int Version => 1;
    
    public void Up(SqliteConnection connection, SqliteTransaction transaction)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;

        command.CommandText =
            """
            CREATE TABLE BankAccounts
            (
                Id INTEGER PRIMARY KEY,
                Balance TEXT NOT NULL  
            );

            CREATE TABLE BankTransactions
            (
                Id INTEGER PRIMARY KEY,
                AccountId INTEGER NOT NULL,
                Type INTEGER NOT NULL,
                Amount TEXT NOT NULL,
                Timestamp TEXT NOT NULL,
                Description TEXT NOT NULL,
                
                FOREIGN KEY (AccountId) 
                REFERENCES BankAccounts (Id);
            );
            
            CREATE INDEX IX_BankTransactions_AccountId
                ON BankTransactions (AccountId);
            """;
        
        command.ExecuteNonQuery();
    }
}