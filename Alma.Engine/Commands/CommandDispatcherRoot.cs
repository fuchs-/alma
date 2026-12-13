namespace Alma.Engine.Commands;

internal class CommandDispatcherRoot : DispatcherCommand
{
    public CommandDispatcherRoot()
        : base(
            "root",
            new List<ICommand>
            {
                new BankCommand()
            },
            shouldShowAvailableSubcommands:false
        ) { }
}