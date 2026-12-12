using System.Globalization;
using Alma.Engine.Banking;

namespace Alma.Engine.Persistence.Repositories;

internal class BankAccountRepository : IBankAccountRepository
{
    private readonly IDatabaseConnection _database;

    public BankAccountRepository(IDatabaseConnection database)
    {
        _database = database;
    }
    
    public BankAccount? Get(long id)
    {
        using var command = _database.CreateCommand(
            """
            SELECT Balance
            FROM BankAccounts
            WHERE Id = @id
            """
            );
        command.AddParameter("@id", id);

        var balanceStr = command.ExecuteScalar<string>();
        
        if (balanceStr is null)
            return null;
        
        return new BankAccount(
            id,
            decimal.Parse(
                balanceStr, 
                CultureInfo.InvariantCulture
                )
            );
    }

    public void Save(BankAccount account)
    {
        using var command = _database.CreateCommand(
            """
            INSERT INTO BankAccounts (Id, Balance)
            VALUES (@id, @balance)
            ON CONFLICT (Id)
            DO UPDATE SET Balance = excluded.Balance;
            """
            );
        
        command.AddParameter("@id", account.Id);
        command.AddParameter(
            "@balance", 
            account.Balance.ToString(CultureInfo.InvariantCulture)
            );

        command.Execute();
    }
}
