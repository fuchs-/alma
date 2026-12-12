using Alma.Engine.Core;

namespace Alma.Engine.Banking;

internal interface IBankAccountRepository
{
    BankAccount? Get(long id);
    void Save(BankAccount account);
}
