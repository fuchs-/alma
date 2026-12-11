using Alma.Engine.Core;

namespace Alma.Engine.Banking;

internal class BankService : IEngineService
{
    private IBankAccountRepository? _bankAccountRepo;
    private IBankTransactionRepository? _bankTransactionRepo;
    
    public void Initialize()
    {
    }
    
    public void Dispose() { }

    public bool CreateAccountWithId(long id)
    {
        if (_bankAccountRepo is null)
            throw new InvalidOperationException("Bank Service is not initialized");
        
        if (_bankAccountRepo.Get(id) is not null)
            return false;

        var account = new BankAccount(id, 0);
        _bankAccountRepo.Save(account);
        
        return true;
    }
}
