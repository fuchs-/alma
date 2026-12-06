namespace Alma.Network.Banking;

internal class Bank(
    IBankAccountRepository accountRepo,
    IBankTransactionRepository transactionRepo
    )
{
    private readonly IBankAccountRepository _accountRepository = accountRepo;
    private readonly IBankTransactionRepository _transactionRepository = transactionRepo;
}
