using Alma.Network.Persistence;

namespace Alma.Network.Core;

internal class NetworkServiceContext(PersistenceService persistence)
    : INetworkServiceContext
{
    private readonly PersistenceService _persistence;


    public PersistenceService GetPersistence()
        => _persistence;
}