namespace Alma.Engine.Banking;

public readonly record struct BankTransaction(
    long Id,
    long AccountId,
    BankTransactionType Type,
    decimal Amount,
    DateTimeOffset Timestamp,
    string Description
    );

public enum BankTransactionType
{
    Deposit,
    Withdrawal,
}
