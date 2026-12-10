using Alma.Network.Persistence;

namespace Alma.Network.Core;

internal interface INetworkServiceContext
{
    PersistenceService GetPersistence();
}
