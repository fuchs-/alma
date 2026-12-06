namespace Alma.Network.Economy;

internal interface IBankTransactionRepository
{
    BankTransaction? Get(long id);
    void Add(BankTransaction transaction);
    IReadOnlyList<BankTransaction> GetByAccount(long accountId, int limit = 50, int offset = 0);
}
