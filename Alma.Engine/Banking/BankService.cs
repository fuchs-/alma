using Alma.Engine.Core;
using Alma.Engine.Persistence;
using Alma.Engine.Persistence.Repositories;

namespace Alma.Engine.Banking;

internal class BankService : IEngineService
{
    private BankAccountRepository _accountRepo = null!;
    private BankTransactionRepository _transactionRepo = null!;
    
    public void Initialize(EngineContext context)
    {
        var persistence = context.GetService<PersistenceService>();
        _accountRepo = persistence.BankAccountRepository;
        _transactionRepo = persistence.BankTransactionRepository;
    }
    
    public void Dispose() { }

    public decimal? GetBalance(long id)
    {
        var account = _accountRepo.Get(id);
        return account?.Balance;
    }
    
    public bool CreateAccountWithId(long id)
    {
        if (AccountExists(id))
            return false;

        var account = new BankAccount(id, 0);
        _accountRepo.Save(account);
        
        return true;
    }
    
    private bool AccountExists(long id)
        => _accountRepo.Get(id) is not null;

    public bool MakeTransaction(
        long accountId, 
        BankTransactionType type, 
        decimal amount, 
        string description = ""
        )
    {
        // Account exists?
        if (_accountRepo.Get(accountId) is not { } account)
            return false;

        // Account has funds?
        if (type == BankTransactionType.Withdrawal
            && account.Balance < amount)
            return false;

        account.ApplyTransaction(type, amount);
        
        _accountRepo.Save(account);
        
        var transaction = new BankTransaction(
            _transactionRepo.NextId, 
            accountId, 
            type, 
            amount, 
            DateTime.Now, 
            description
            );
        _transactionRepo.Add(transaction);
        
        return true;
    }
}
