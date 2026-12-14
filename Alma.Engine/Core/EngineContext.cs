using Alma.Engine.Banking;
using Alma.Engine.Persistence;
using Alma.Engine.Triggers;

namespace Alma.Engine.Core;

internal record EngineContext(
    PersistenceService Persistence,
    TriggerService Trigger,
    BankService Bank
    );
