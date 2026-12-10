using Alma.Network.Core;

namespace Alma.Network.Banking;

internal class BankService : INetworkService
{
    private IBankAccountRepository? _bankAccountRepo;
    private IBankTransactionRepository? _bankTransactionRepo;
    
    public void Initialize(INetworkServiceContext context)
    {
        _bankAccountRepo = context.GetPersistence().BankAccountRepository;
        _bankTransactionRepo = context.GetPersistence().BankTransactionRepository;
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
