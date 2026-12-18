namespace Alma.Engine.Core;

internal interface IEngineService : IDisposable
{
    void Initialize(EngineContext context);

    void TriggerDidRun(string id, bool success) { }
}
