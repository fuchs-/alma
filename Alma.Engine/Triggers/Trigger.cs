using Alma.Engine.Core;

namespace Alma.Engine.Triggers;

internal record Trigger(
    string Id,
    DateTime Timestamp,
    TriggerAction Action
    );