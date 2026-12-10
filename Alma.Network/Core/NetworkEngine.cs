using Alma.Network.Persistence;

namespace Alma.Network.Core;

// Main Class - this represents the Network
public class NetworkEngine : IDisposable
{
    private readonly List<INetworkService> _services = [];

    private readonly PersistenceService _persistenceService;

    public NetworkEngine()
    {
        _persistenceService = new PersistenceService();
        _services.Add(_persistenceService);
    }
    
    // Initialize the Network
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
    
    public string Execute(params string[] args)
    {
        return "Input: " + string.Join(", ", args);
    }
}
