using Alma.Engine.Banking;
using Alma.Engine.Core;
using Alma.Engine.Terminal;

namespace Alma.Engine.Commands;

internal class BankCommand : DispatcherCommand
{
    public BankCommand()
        : base(
            "bank", 
            new List<ICommand>()
            ) { }

    public override void Execute(
        string[] args, 
        ITerminalOut stdout, 
        EngineContext context)
    {
        if (args.Length > 0)
        {
            base.Execute(args, stdout, context);
            return;
        }
        
        stdout.WriteLine("================");
        stdout.WriteLine("Bank of A");
        stdout.WriteLine("================");

        var bank = context.GetService<BankService>();
        
        var accountId = EngineConfig.PlayerBankAccountId;
        var balance = bank.GetBalance(accountId) ?? 0;
         
        stdout.WriteLine($"Account # {accountId}");
        stdout.WriteLine($"Balance   {balance}");
    }
}