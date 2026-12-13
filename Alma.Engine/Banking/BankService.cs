using Alma.Engine.Core;

namespace Alma.Engine.Banking;

internal class BankService(
    IBankAccountRepository _bankAccountRepo, 
    IBankTransactionRepository _bankTransactionRepo
    ) 
    : IEngineService
{
    public void Initialize()
    {
    }
    
    public void Dispose() { }

    public decimal? GetBalance(long id)
    {
        var account = _bankAccountRepo.Get(id);
        return account?.Balance;
    }
    
    public bool CreateAccountWithId(long id)
    {
        if (AccountExists(id))
            return false;

        var account = new BankAccount(id, 0);
        _bankAccountRepo.Save(account);
        
        return true;
    }
    
    private bool AccountExists(long id)
        => _bankAccountRepo.Get(id) is not null;
}
