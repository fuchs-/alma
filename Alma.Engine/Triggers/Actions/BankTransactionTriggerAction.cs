using Alma.Engine.Banking;
using Alma.Engine.Core;

namespace Alma.Engine.Triggers.Actions;

internal class BankTransactionTriggerAction : TriggerAction
{
    private readonly long _accountId;
    private readonly BankTransactionType _type;
    private readonly decimal _amount;
    private readonly string _description;
    
    public BankTransactionTriggerAction(
        long accountId, 
        BankTransactionType type, 
        decimal amount, 
        string description,
        bool isRecurrent
        ) 
        : base("BankDeposit")
    {
        _accountId = accountId;
        _type = type;
        _amount = amount;
        _description = description;
    }

    public override bool Run(EngineContext context)
        => context
            .GetService<BankService>()
            .MakeTransaction(
            _accountId,
            _type,
            _amount,
            _description
            );
}
