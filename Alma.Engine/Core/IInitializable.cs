namespace Alma.Engine.Core;

internal interface IInitializable : IDisposable
{
    void Initialize();
}
