using Alma.Network.Persistence;
using Alma.Network.Terminal;

namespace Alma.Network.Core;

// Main Class - this represents the Network
public class NetworkEngine : IDisposable
{
    private readonly List<INetworkService> _services = [];

    private readonly PersistenceService _persistenceService;

    public NetworkEngine(string databaseFilePath)
    {
        _persistenceService = new PersistenceService(databaseFilePath);
        _services.Add(_persistenceService);
    }
    
    public void Initialize()
    {
        var context = new NetworkServiceContext(_persistenceService);
        foreach (var service in _services)
        {
            service.Initialize(context);
        }
    }
    
    public void Dispose()
    {
        foreach (var service in _services)
        {
            service.Dispose();
        }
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
