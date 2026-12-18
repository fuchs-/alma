using Alma.Engine.Banking;
using Alma.Engine.Network;
using Alma.Engine.Persistence;
using Alma.Engine.Triggers;

namespace Alma.Engine.Core;

internal class EngineContext
{
    private readonly Dictionary<EngineServiceId, IEngineService> _services = [];

    public EngineContext(
        PersistenceService persistence,
        TriggerService trigger,
        BankService bank,
        NetworkService network
        )
    {
        _services.Add(EngineServiceId.Persistence, persistence);
        _services.Add(EngineServiceId.Triggers, trigger);
        _services.Add(EngineServiceId.Banking, bank);
        _services.Add(EngineServiceId.Network, network);
    }

    public IEngineService GetService(EngineServiceId id)
    {
        return _services[id];
    }
    
    public T GetService<T>()
        where T : IEngineService
    {
        return _services.Values.OfType<T>().First();
    }
}
