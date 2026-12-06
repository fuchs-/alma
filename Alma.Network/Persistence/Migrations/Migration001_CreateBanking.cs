namespace Alma.Network.Persistence.Migrations;

internal class Migration001_CreateBanking : IDatabaseMigration
{
    public int Version => 1;
    
    public void Up(IDatabaseConnection database)
    {
        using var command = database.CreateCommand(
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
                REFERENCES BankAccounts (Id)
            );
            
            CREATE INDEX IX_BankTransactions_AccountId
                ON BankTransactions (AccountId);
            """
            );
        command.Execute();
    }
}