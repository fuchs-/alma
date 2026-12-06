namespace Alma.Network.Banking;

public readonly record struct BankTransaction(
    long Id,
    long AccountId,
    TransactionType Type,
    decimal Amount,
    DateTimeOffset Timestamp,
    string Description
    );

public enum TransactionType
{
    Deposit,
    Withdrawal,
}
