using Alma.Engine.Core;

namespace Alma.Engine.Triggers;

internal record Trigger(
    string Id,
    DateTime Timestamp,
    TriggerAction Action,
    EngineServiceId OwnerId = EngineServiceId.None
    )
{
    public bool ShouldNotifyOwner =>  OwnerId != EngineServiceId.None;
}
    