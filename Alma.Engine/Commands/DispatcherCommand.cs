using Alma.Engine.Core;
using Alma.Engine.Terminal;

namespace Alma.Engine.Commands;

internal class DispatcherCommand : ICommand
{
    private readonly string _name;
    private readonly string _fullName;
    private readonly Dictionary<string, ICommand> _subcommands;
    private readonly bool _showAvailableSubcommands;
    
    public string Name => _name;

    public DispatcherCommand(
        string name, 
        IEnumerable<ICommand> subcommands,
        string? fullName = null,
        bool shouldShowAvailableSubcommands = true
        )
    {
        _name = name;
        _subcommands = subcommands.ToDictionary(
            c => c.Name,
            StringComparer.InvariantCultureIgnoreCase
        );
        _showAvailableSubcommands = shouldShowAvailableSubcommands;
        _fullName = fullName ?? name;
    }
    
    public virtual void Execute(string[] args, ITerminalOut stdout, EngineContext context)
    {
        if (args.Length == 0)
        {
            if (_showAvailableSubcommands)
                stdout.WriteAvailableSubcommands(_fullName, _subcommands.Keys);
            else
                stdout.WriteLine();
            return;
        }
        
        if (!_subcommands.TryGetValue(args[0], out var command))
        {
            stdout.WriteCommandNotFound(args[0]);
            return;
        }
        
        command.Execute(args.Skip(1).ToArray(), stdout, context);
    }
}
