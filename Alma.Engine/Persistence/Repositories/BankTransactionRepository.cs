using System.Data;
using System.Globalization;
using Alma.Engine.Banking;

namespace Alma.Engine.Persistence.Repositories;

internal class BankTransactionRepository : RepositoryBase
{
    public long NextId { get; private set; }
    
    public BankTransactionRepository(IDatabaseConnection database)
        : base(database) { }

    public override void Initialize()
    {
        using var command = _database.CreateCommand(
            """
            SELECT COALESCE(MAX(Id), 0) + 1
            FROM BankTransactions;
            """
            );
        NextId = command.ExecuteScalar<long>();
    }

    public BankTransaction? Get(long id)
    {
        using var command = _database.CreateCommand(
            """
            SELECT Id, AccountId, Type, Amount, Timestamp, Description
            FROM BankTransactions
            WHERE Id = @Id
            """
            );
        command.AddParameter("@Id", id);

        using var reader = command.ExecuteQuery();
        
        return reader.Read() ?  ReadTransaction(reader) : null;
    }
    
    public void Add(BankTransaction transaction)
    {
        using var command = _database.CreateCommand(
            """
            INSERT INTO BankTransactions (Id, AccountId, Type, Amount, Timestamp, Description)
            VALUES (@Id, @AccountId, @Type, @Amount, @Timestamp, @Description)
            """
            );
        command.AddParameter("@Id", transaction.Id);
        command.AddParameter("@AccountId", transaction.AccountId);
        command.AddParameter("@Type", (int)transaction.Type);
        command.AddParameter(
            "@Amount", 
            transaction.Amount.ToString(CultureInfo.InvariantCulture)
            );
        command.AddParameter(
            "@Timestamp", 
            transaction.Timestamp.ToString("O", CultureInfo.InvariantCulture)
            );
        command.AddParameter("@Description", transaction.Description);

        command.Execute();

        NextId++;
    }

    public IReadOnlyList<BankTransaction> GetByAccount(long accountId, int limit = 50, int offset = 0)
    {
        using var command = _database.CreateCommand(
            """
            SELECT Id, AccountId, Type, Amount, Timestamp, Description
            FROM BankTransactions
            WHERE AccountId = @AccountId
            ORDER BY Timestamp DESC, Id DESC
            LIMIT @Limit, OFFSET @Offset
            """
            );
        command.AddParameter("@AccountId", accountId);
        command.AddParameter("@Limit", limit);
        command.AddParameter("@Offset", offset);

        using var reader = command.ExecuteQuery();
        
        var ret =  new List<BankTransaction>();

        while (reader.Read())
        {
            ret.Add(ReadTransaction(reader));
        }
        
        return ret.AsReadOnly();
    }

    private BankTransaction ReadTransaction(IDataReader reader)
    {
        var amount = decimal.Parse(
            reader.GetString(3), 
            CultureInfo.InvariantCulture
        );
        var timestamp = DateTimeOffset.Parse(
            reader.GetString(4), 
            CultureInfo.InvariantCulture, 
            DateTimeStyles.RoundtripKind
        );

        return new BankTransaction(
            reader.GetInt64(0),
            reader.GetInt64(1),
            (BankTransactionType)reader.GetInt32(2),
            amount,
            timestamp,
            reader.GetString(5)
        );
    }
}