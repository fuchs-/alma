namespace Alma.Network.Banking;

public class BankAccount(long id, decimal balance)
{
    public long Id { get; } = id;
    public decimal Balance { get; private set; } = balance;
    
    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount));
        
        Balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount));
        if (amount > Balance)
            throw new InvalidOperationException("Insufficient funds.");
        
        Balance -= amount;
    }
    
    public static BankAccount CreateNew(long id) 
        => new BankAccount(id, 0);
}
