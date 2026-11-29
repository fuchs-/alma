namespace Alma.Network.Economy;

internal class Bank(
    IBankAccountRepository accountRepo,
    IBankTransactionRepository transactionRepo
    )
{
    private readonly IBankAccountRepository _accountRepository = accountRepo;
    private readonly IBankTransactionRepository _transactionRepository = transactionRepo;
}
