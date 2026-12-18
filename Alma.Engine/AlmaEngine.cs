using Alma.Engine.Banking;
using Alma.Engine.Commands;
using Alma.Engine.Core;
using Alma.Engine.Network;
using Alma.Engine.Persistence;
using Alma.Engine.Terminal;
using Alma.Engine.Triggers;
using Alma.Engine.World;

namespace Alma.Engine;

// *** LONG LIVE THE MOTHER CLASS ***
public class AlmaEngine : IInitializable
{
    private readonly TriggerService _triggers;
 
    private readonly List<IEngineService> _services;
    private readonly EngineContext _context;
    private readonly CommandDispatcherRoot _commandDispatcher;

    public AlmaEngine(string databaseFilePath)
    {
        var persistence = new PersistenceService(databaseFilePath);
        _triggers = new();
        var network = new NetworkService();
        var bank = new BankService();

        _services =
        [
            persistence,
            _triggers,
            network,
            bank
        ];
        _context = new(
            persistence, 
            _triggers, 
            bank,
            network
            );
        
        _commandDispatcher = new CommandDispatcherRoot();
    }
    
    public void Initialize()
    {
        foreach (var service in _services)
            service.Initialize(_context);

        WorldInitializer.Run(_context);
    }
    
    public void Dispose()
    {
        for (var i = _services.Count - 1; i >= 0; i--)
            _services[i].Dispose();
    }
    
    public ITerminalEngine OpenTerminal()
    {
        return new TerminalEngine(this);
    }

    internal void SubmitCommand(string[] args, ITerminalOut stdout)
    {
        _triggers.RunTriggers(_context);
        _commandDispatcher.Execute(args, stdout, _context);
    }
}
