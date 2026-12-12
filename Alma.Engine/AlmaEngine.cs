using Alma.Engine.Banking;
using Alma.Engine.Core;
using Alma.Engine.Network;
using Alma.Engine.Persistence;
using Alma.Engine.Terminal;

namespace Alma.Engine;

// *** LONG LIVE THE MOTHER CLASS ***
public class AlmaEngine : IInitializable
{
    private readonly List<IEngineService> _services;

    private readonly PersistenceService _persistence;
    private readonly NetworkService _network;
    private readonly BankService _bank;

    public AlmaEngine(string databaseFilePath)
    {
        _persistence = new(databaseFilePath);
        _network = new();
        
        _bank = new(
            _persistence.BankAccountRepository, 
            _persistence.BankTransactionRepository
            );

        _services =
        [
            _persistence,
            _network,
            _bank
        ];
    }
    
    public void Initialize()
    {
        foreach (var service in _services)
            service.Initialize();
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

    public string SubmitCommand(string[] args)
    {
        return "Input: " + string.Join(", ", args);
    }
}
