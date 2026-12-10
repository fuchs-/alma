namespace Alma.Network.Core;

internal interface INetworkService : IDisposable
{
    void Initialize(INetworkServiceContext context);
}