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
    private readonly PersistenceService _persistence;
    private readonly TriggerService _triggers;
    private readonly NetworkService _network;
    private readonly BankService _bank;
 
    private readonly List<IEngineService> _services;
    private readonly EngineContext _context;
    private readonly CommandDispatcherRoot _commandDispatcher;

    public AlmaEngine(string databaseFilePath)
    {
        _persistence = new(databaseFilePath);
        _triggers = new();
        _network = new();
        
        _bank = new(
            _persistence.BankAccountRepository, 
            _persistence.BankTransactionRepository
            );

        _services =
        [
            _persistence,
            _triggers,
            _network,
            _bank
        ];
        _context = new(
            _persistence, 
            _triggers, 
            _bank
            );
        _commandDispatcher = new CommandDispatcherRoot();
    }
    
    public void Initialize()
    {
        foreach (var service in _services)
            service.Initialize();

        var worldInitializer = new WorldInitializer(_context);
        worldInitializer.Run();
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
