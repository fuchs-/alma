namespace Alma.Network.Banking;

internal interface IBankAccountRepository
{
    BankAccount? Get(long id);
    void Save(BankAccount account);
}
