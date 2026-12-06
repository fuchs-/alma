namespace Alma.Network.Economy;

internal interface IBankAccountRepository
{
    BankAccount? Get(long id);
    void Save(BankAccount account);
}
